using FinanceTrackerApi.DTOs;
using FinanceTrackerApi.Models;

namespace FinanceTrackerApi.Services
{
    public interface ITransactionService
    {
        public Task<List<Transaction>> GetAllAsync(string type,int? categoryId,DateTime? startDate,DateTime? endDate);

        public Task<Transaction?> GetByIdAsync(int id);

        public Task<Transaction> CreateAsync(CreateTransactionDto dto);

        public Task<Transaction?> UpdateAsync(int id, UpdateTransactionDto dto);

        public Task<bool> DeleteAsync(int id);

        public Task<SummaryDto> GetSummaryAsync(int? year, int? month);

    }
   
}
