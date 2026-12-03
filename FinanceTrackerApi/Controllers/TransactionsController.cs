using FinanceTrackerApi.Models;
using Microsoft.AspNetCore.Mvc;



//DTOs dosyalarini ekleriz .. is added DTOs
using FinanceTrackerApi.DTOs;
//Service komutlarini baglariz
using FinanceTrackerApi.Services;
using Microsoft.AspNetCore.Authorization;

namespace FinanceTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //Guvenlik kontrolu icin Authorize eklenir. Bu sayede kullanici girisi yapmadan bu controllerdaki metodlara erisim saglanir.
    [Authorize]
    public class TransactionsController : ControllerBase
    {


        //yeni tanimlamamiz static listi artik silip yerine AppDbContext ile veritabanina baglaniriz. Bu sayede veriler kalici olur.
        //Tum metolari da async olarak degistiririz. Bu sayede veritabanina baglanirken uygulama donmez ve beklemez.>>>senkronizasyonlu sekilde calismasini saglar.
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        //Get all user transactions
        [HttpGet]
        public async Task<IActionResult> GetAll(//Metodun parametreleri, sorgu parametreleri olarak tanımlanır ve [FromQuery] özniteliği ile işaretlenir. Bu sayede, istemciden gelen sorgu parametreleri doğrudan metodun parametrelerine bağlanır.
                                                [FromQuery] string? type,
                                                [FromQuery] int? categoryId,
                                                [FromQuery] DateTime? startDate,
                                                [FromQuery] DateTime? endDate)
        {

            var transactions = await _transactionService.GetAllAsync(type, categoryId, startDate, endDate);
            if(transactions == null || transactions.Count == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok(transactions);
            }

        }


        //id is the found user
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var transaction = await _transactionService.GetByIdAsync(id);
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
            var transaction = await _transactionService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
        }

        //user Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTransactionDto dto)
        {
            var transaction = await _transactionService.UpdateAsync(id, dto);
            if (transaction == null)
            {
                return NotFound();
            }
            else
            {

                return Ok(transaction);
            }


        }

        //User Delete || Sadece servis cagirir HTTP cevabi doner || Artik Services den yanit doner
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _transactionService.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }
            
            return NoContent();

        }


    }
}
