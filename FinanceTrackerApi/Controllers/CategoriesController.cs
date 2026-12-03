using Microsoft.AspNetCore.Mvc;

//EF core kutuphanesi dahil edilir.... Edilmezse C#, ToListAsync() metodunu yanlış bir sınıfta (AsyncEnumerable) arıyor.
using Microsoft.EntityFrameworkCore;
using FinanceTrackerApi.Models;
using FinanceTrackerApi.Data;
using Microsoft.AspNetCore.Authorization;
namespace FinanceTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //Guvenlik kontrolu icin Authorize eklenir. Bu sayede kullanici girisi yapmadan bu controllerdaki metodlara erisim engellenir.
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories.AsNoTracking().ToListAsync(); // Eger AsNoTracking eklersek okuma performansi artar..

            // Implementation for getting categories
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] string categoryName)
        {
            var category = new Category { name = categoryName };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Implementation for creating a new category
            return Ok(category);
        }
    }
}
