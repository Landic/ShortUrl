using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ShortUrl.Domain.Entities;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Infastructure.Data;

namespace ShortUrl.Infastructure.Repositories
{
    public class ShortUrlRepository : IShortUrlRepository
    {
        private readonly ShortUrlDbContext _context;

        public ShortUrlRepository(ShortUrlDbContext context)
        {
            _context = context;
        }

        public Task<bool> ExistsAsync(string originalUrl)
        {
            return _context.ShortUrls.AnyAsync(x => x.OriginalUrl == originalUrl);
        }

        public Task<ShortUrls?> GetByShortCodeAsync(string shortCode)
        {
            return _context.ShortUrls
                .Include(x => x.CreatedBy)
                .FirstOrDefaultAsync(x => x.ShortCode == shortCode);
        }

        public async Task<IEnumerable<ShortUrls>> GetAllAsync()
        {
            return await _context.ShortUrls
                .Include(x => x.CreatedBy)
                .ToListAsync();
        }

        public async Task AddAsync(ShortUrls shortUrl)
        {
            await _context.ShortUrls.AddAsync(shortUrl);
        }

        public void Remove(ShortUrls shortUrl)
        {
            _context.ShortUrls.Remove(shortUrl);
        }

        public Task<ShortUrls?> GetByIdAsync(int id)
        {
            return _context.ShortUrls.FindAsync(id).AsTask();
        }
    }
}
