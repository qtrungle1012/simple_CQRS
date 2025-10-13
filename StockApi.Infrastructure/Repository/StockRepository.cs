using Microsoft.EntityFrameworkCore;
using StockApi.Domain.Common;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;
using StockApi.Infrastructure.Data;

namespace StockApi.Infrastructure.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;
        public StockRepository(ApplicationDbContext context) => _context = context;
        public async Task<Stock> CreateAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();
            return stock;
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _context.Stocks
                 .Where(model => model.Id == id)
                 .ExecuteDeleteAsync();
        }

        public async Task<List<Stock>> GetAllAsync()
        {
            return await _context.Stocks.Include(c => c.Comments).ToListAsync();
        }

        public async Task<Stock?> GetByIdAsync(int id)
        {
            return await _context.Stocks.Include(c => c.Comments).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PageResponse<Stock>> GetPagedStocksAsync(int pageNumber, int pageSize)
        {
            var stocks = await _context.Stocks
                            .FromSqlRaw("EXEC sp_GetStocksPaged @PageNumber = {0}, @PageSize = {1}", pageNumber, pageSize).ToListAsync();
            var totalItems = await _context.Stocks.CountAsync();
            return new PageResponse<Stock>(stocks, totalItems, pageNumber, pageSize);
        }

        public async Task<int> UpdateAsync(int id, Stock stock)
        {
            return await _context.Stocks
                 .Where(model => model.Id == id)
                 .ExecuteUpdateAsync(setters => setters
                   .SetProperty(m => m.MarketCap, stock.MarketCap)
                   .SetProperty(m => m.Purchase, stock.Purchase)
                   .SetProperty(m => m.CompanyName, stock.CompanyName)
                   .SetProperty(m => m.Symbol, stock.Symbol)
                   .SetProperty(m => m.LastDiv, stock.LastDiv)
                 );
        }

    }
}
