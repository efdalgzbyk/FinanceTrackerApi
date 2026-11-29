using FinanceTrackerApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

//DTOs dosyalarini ekleriz .. is added DTOs
using FinanceTrackerApi.DTOs;


namespace FinanceTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private static List<Transaction> _transactions = new(); // _transactions dememiz burda aslinada pointerini aldigimiz anlamina geliyor


        static TransactionsController()
        {
            _transactions.Add(new Transaction(1, "Sample Transaction", 100.0m, "Income", DateTime.Now));
            _transactions.Add(new Transaction(2, "Sample Transaction 2", 50.0m, "Expense", DateTime.Now));
            _transactions.Add(new Transaction(3, "Sample Transaction 3", 75.0m, "Income", DateTime.Now));
        }

        //5 endpoint in this era

        //Get all user transactions
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_transactions);
        }


        //id is the found user
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == id);
            if(transaction == null)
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
        public IActionResult Create([FromBody] CreateTransactionDto dto) 
        {
            int newId;

            if (_transactions.Any())
            {
                 newId = _transactions.Max(t => t.Id) + 1;
            }
            else
            {
                newId = 1;
            }

            Transaction newmember = new Transaction(newId,dto.title, dto.amount, dto.type, dto.date);

            _transactions.Add(newmember);

            return CreatedAtAction(nameof(GetById), new { id = newmember.Id }, newmember);
        
        }

        //user Update
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateTransactionDto dto)
        {

            var transaction = _transactions.FirstOrDefault(t=> t.Id == id);
            if (transaction == null)
            {
                return NotFound();
            }

            transaction.Title = dto.title;
            transaction.Amount = dto.amount;
            transaction.Type = dto.type;
            transaction.Date = dto.date;

            return NoContent();

        }

        //User Delete
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var transaction = _transactions.FirstOrDefault(t => t.Id == id);
            if (transaction == null)
            {
                return NotFound();
            }
            else
            {
                _transactions.Remove(transaction);
                return Ok(transaction);
            }
        }


    }
}
