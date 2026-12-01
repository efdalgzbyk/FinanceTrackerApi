using FinanceTrackerApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

//EF core kutuphanesi dahil edilir.... Edilmezse C#, ToListAsync() metodunu yanlış bir sınıfta (AsyncEnumerable) arıyor.
using Microsoft.EntityFrameworkCore; 

//DTOs dosyalarini ekleriz .. is added DTOs
using FinanceTrackerApi.DTOs;
using FinanceTrackerApi.Data;


namespace FinanceTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {


        //yeni tanimlamamiz static listi artik silip yerine AppDbContext ile veritabanina baglaniriz. Bu sayede veriler kalici olur.
        //Tum metolari da async olarak degistiririz. Bu sayede veritabanina baglanirken uygulama donmez ve beklemez.>>>senkronizasyonlu sekilde calismasini saglar.
        private readonly AppDbContext _context;

        public TransactionsController(AppDbContext context)
        {
            _context = context;
        }


        //Get all user transactions
        [HttpGet]
        public async Task<IActionResult> GetAll(//Metodun parametreleri, sorgu parametreleri olarak tanımlanır ve [FromQuery] özniteliği ile işaretlenir. Bu sayede, istemciden gelen sorgu parametreleri doğrudan metodun parametrelerine bağlanır.
                                                [FromQuery] string? type,
                                                [FromQuery] int? categoryId,
                                                [FromQuery] DateTime? startDate,
                                                [FromQuery] DateTime? endDate)
        {
            var query = _context.Transactions //Sorugu hazirlanmasi
                        .AsNoTracking() // Sadece okuma yaptigimiz icin EF coreu degisiklik takibini aradan kaldiriir ve boylece ram tuketimini azaltmis oluruz..
                        .Include(t => t.Category) //SQL'deki JOIN işlemidir; harcamayla birlikte kategori bilgisini de getirir.
                        .AsQueryable(); 

            if (!string.IsNullOrEmpty(type))
                query = query.Where(t => t.Type == type);

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId.Value);

            if (startDate.HasValue)
                query = query.Where(t => t.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.Date <= endDate.Value);

            var transactions = await query.ToListAsync();
            return Ok(transactions);
        }


        //id is the found user
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(transaction);
            }

        }

        //new user add
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto) 
        {
            var transaction = _context.Transactions.Add(new Transaction
            {
                Title = dto.title,
                Amount = dto.amount,
                Type = dto.type,
                Date = dto.date,
                CategoryId = dto.categoryId.HasValue ? dto.categoryId.Value : (int?)null
            });
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = transaction.Entity.Id }, transaction.Entity);
        }

        //user Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTransactionDto dto)
        {
           var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            else
            {
                transaction.Title = dto.title;
                transaction.Amount = dto.amount;
                transaction.Type = dto.type;
                transaction.Date = dto.date;
                transaction.CategoryId = dto.categoryId.HasValue ? dto.categoryId.Value : (int?)null;
                await _context.SaveChangesAsync();
                return Ok(transaction);
            }


        }

        //User Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if(transaction == null)
            {
                return NotFound();
            }
            else
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
                return Ok(transaction);
            }

        }


    }
}
