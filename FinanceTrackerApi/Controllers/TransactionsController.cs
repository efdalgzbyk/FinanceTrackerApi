using FinanceTrackerApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private static List<Transaction> _transactions = new();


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
        public IActionResult Create([FromBody] Transaction newTransaction) 
        { 
            if(newTransaction != null)
            {
                newTransaction.Id = _transactions.Any() ? _transactions.Max(t => t.Id) + 1 : 1;
                _transactions.Add(newTransaction);
                return CreatedAtAction(nameof(GetById), new { id = newTransaction.Id },newTransaction);
            }
            else
            {
                return BadRequest();
            }
        }

        //user Update
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Transaction updatedTransaction)
        {

            if(updatedTransaction == null || updatedTransaction.Id != id)
            {
                return BadRequest();
            }
            else
            {
                var existingTransaction = _transactions.FirstOrDefault(t => t.Id == id);
                if (existingTransaction == null)
                {
                    return new NotFoundResult();
                }
                else
                {
                    existingTransaction.Title = updatedTransaction.Title;
                    existingTransaction.Amount = updatedTransaction.Amount;
                    existingTransaction.Type = updatedTransaction.Type;
                    existingTransaction.Date = updatedTransaction.Date;
                    return new OkObjectResult(existingTransaction);
                }
            }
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
