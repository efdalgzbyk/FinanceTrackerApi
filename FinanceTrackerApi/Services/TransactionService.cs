using FinanceTrackerApi.Data;
using FinanceTrackerApi.DTOs;
using FinanceTrackerApi.Models;
using Microsoft.AspNetCore.Mvc;

//EF core kutuphanesi dahil edilir.... Edilmezse C#, ToListAsync() metodunu yanlış bir sınıfta (AsyncEnumerable) arıyor.
using Microsoft.EntityFrameworkCore;

//Transaction service sadece veri tabani isi yapar HTTP bilmez

namespace FinanceTrackerApi.Services
{
    public class TransactionService : ITransactionService
    {

        
        private readonly AppDbContext _context;

        public TransactionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Transaction>> GetAllAsync(//Metodun parametreleri, sorgu parametreleri olarak tanımlanır ve [FromQuery] özniteliği ile işaretlenir. Bu sayede, istemciden gelen sorgu parametreleri doğrudan metodun parametrelerine bağlanır.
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

            return await query.ToListAsync();


        }

        //Id Found
        public async Task<Transaction?> GetByIdAsync(int id)
        {
            return await _context.Transactions.FindAsync(id);
                
        }

        //New User Add
        public async Task<Transaction> CreateAsync([FromBody] CreateTransactionDto dto)
        {
            var transaction = new Transaction
            {
                Title = dto.title,
                Amount = dto.amount,
                Type = dto.type,
                Date = dto.date,
                CategoryId = dto.categoryId 
            };
            
            _context.Transactions.Add(transaction);

            await _context.SaveChangesAsync();

            return transaction;
        }

        //User Update
        public async Task<Transaction?> UpdateAsync(int id, [FromBody] UpdateTransactionDto dto)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            
            if (transaction == null) return null;

            transaction.Title = dto.title;
            transaction.Amount = dto.amount;
            transaction.Type = dto.type;
            transaction.Date = dto.date;
            transaction.CategoryId = dto.categoryId;
            await _context.SaveChangesAsync();
            return transaction;

        }


        //Transaction daki Delete metodunu buraya bagladik
        public async Task<bool> DeleteAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return false;
            }
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        //
        public async Task<SummaryDto> GetSummaryAsync(int? year, int? month)
        {
            var query = _context.Transactions.AsNoTracking().AsQueryable();

            if (year.HasValue) query = query.Where(t => t.Date.Year == year.Value);

            if (month.HasValue) query = query.Where(t => t.Date.Month == month.Value);



            var transaction = await query.ToListAsync();

            var totalIncome = transaction
                .Where(t => t.Type == "Income")
                .Sum(t => t.Amount);

            var totalExpense = transaction
                .Where(t => t.Type == "Expense")
                .Sum(t => t.Amount);

            return new SummaryDto
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                Balance = totalIncome - totalExpense,
                TransactionCount = transaction.Count
            };








        }


    }
}
