using Microsoft.EntityFrameworkCore;
using FinanceTrackerApi.Models; //sistemin transaction ile cakismamasi icin dogru yonlendirme yapilir. Bu sayede transaction class'ina ulasabiliriz.


namespace FinanceTrackerApi.Data
{
    public class AppDbContext : DbContext
    {
        //AppDbContext sınıfı, Entity Framework Core'un DbContext sınıfından türetilmiştir ve veritabanı işlemlerini yönetir. Bu sınıf, uygulamanın veritabanı ile etkileşim kurmasını sağlar.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        //tabloda transaction tablosunu referans olarak aliriz 
        public DbSet<Transaction> Transactions { get; set; }

        //Category tablosunu referans olarak aliriz
        public DbSet<Category> Categories { get; set; } 
        
        //User tablosunun referans olarak aliriz
        public DbSet<User> User { get; set; }
        
    }
}

