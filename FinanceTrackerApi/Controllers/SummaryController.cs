using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using FinanceTrackerApi.Services;

namespace FinanceTrackerApi.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/(controller)")]
    public class SummaryController : ControllerBase
    {

        private readonly ITransactionService _transactionService;


        public SummaryController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSummary([FromQuery] int? year, [FromQuery] int? month)
        {
            var summary = await _transactionService.GetSummaryAsync(year, month);
            return Ok(summary);
        }


    }
}
