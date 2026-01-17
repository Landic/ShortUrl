using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShortUrl.Application.DTOs.ShortUrls;

namespace ShortUrl.Application.Interfaces
{
    public interface IShortUrlService
    {
        Task<IEnumerable<ShortUrlDto>> GetAllAsync();
        Task<ShortUrlDto> CreateAsync(CreateShortUrlDto dto, int userId, bool isAdmin);
        Task DeleteAsync(int id, int userId, bool isAdmin);
        Task<string> ResolveAsync(string shortCode);
    }
}
