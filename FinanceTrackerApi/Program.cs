using FinanceTrackerApi.Data;
using FinanceTrackerApi.Middlewares;
using FinanceTrackerApi.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

//Database icin bu servisi kaydediyoruz. Bu sayede AppDbContext'i kullanabilecegiz.
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

//AddScope ne demek , Her gelen istegi HTTP istegi icin tek bir TransacationService ornegi olusturur
//istek bitince bellekten temizlenir.
builder.Services.AddScoped<ITransactionService, TransactionService>();

// Jwt authentication konfigrasyonu
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

//Swagger ve "Authorize" (Bearer) Kilit Butonu
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token'ı doğrudan yapıştırın (Başına 'Bearer ' yazmanıza gerek yok)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();





//Hata nesnesinin her istekte oto olusturur ve olusturulan bir oncekini bellketen siler 
app.UseMiddleware<ExceptionMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


//Authentication middleware'i eklenir. Bu sayede gelen isteklerde JWT token doğrulaması yapılır.
app.UseAuthentication(); //once kimlik dogrulama
app.UseAuthorization(); //sonra yetki kontrolu

app.MapControllers();

app.Run();
