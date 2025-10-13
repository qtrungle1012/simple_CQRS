using Microsoft.EntityFrameworkCore;
using StockApi.Domain.Common;
using StockApi.Domain.Entities;
using StockApi.Domain.Interfaces;
using StockApi.Infrastructure.Data;

namespace StockApi.Infrastructure.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;
        public CommentRepository(ApplicationDbContext context) => _context = context;

        public async Task<Comment> CreateAsync(Comment comment)
        {
            await _context.AddAsync(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _context.Comments
                            .Where(m => m.Id == id)
                            .ExecuteDeleteAsync();
        }

        public async Task<List<Comment>> GetAllAsync()
        {
            return await _context.Comments.ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PageResponse<Comment>> GetPagedCommentsAsync(int pageNumber, int pageSize,
                                                                        int? stockId = null,
                                                                        int? userId = null,
                                                                        string? keyword = null)
        {
            // var comments = await _context.Comments
            //                 .FromSqlRaw("EXEC sp_GetCommentsPaged @PageNumber = {0}, @PageSize = {1}", pageNumber, pageSize)
            //                 .ToListAsync();

            // var totalItems = await _context.Comments.CountAsync();

            // return new PageResponse<Comment>(comments, totalItems, pageNumber, pageSize);

            var query = _context.Comments.AsQueryable();
            if (stockId.HasValue) query = query.Where(c => c.StockId == stockId.Value);
            if (userId.HasValue) query = query.Where(c => c.UserId == userId.Value);

            if (!string.IsNullOrEmpty(keyword)) query = query.Where(c => c.Content.Contains(keyword));

            var totalItems = await query.CountAsync();
            var items = await query
                .OrderBy(c => c.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PageResponse<Comment>(items, totalItems, pageNumber, pageSize);
        }


        public async Task<int> UpdateAsync(int id, Comment comment)
        {
            return await _context.Comments
                            .Where(m => m.Id == id)
                            .ExecuteUpdateAsync(setter => setter
                              .SetProperty(m => m.Title, comment.Title)
                              .SetProperty(m => m.Content, comment.Content));
        }
    }
}