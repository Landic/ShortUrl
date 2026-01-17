using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShortUrl.Domain.Entities;

namespace ShortUrl.Domain.Interfaces
{
    public interface IShortUrlRepository
    {
        Task<bool> ExistsAsync(string originalUrl);
        Task<ShortUrls?> GetByIdAsync(int id);
        Task<ShortUrls?> GetByShortCodeAsync(string shortCode);
        Task<IEnumerable<ShortUrls>> GetAllAsync();
        Task AddAsync(ShortUrls shortUrl);
        void Remove(ShortUrls shortUrl);
    }
}
