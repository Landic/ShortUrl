using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Options;
using ShortUrl.Application.Common;
using ShortUrl.Application.DTOs.ShortUrls;
using ShortUrl.Application.Interfaces;
using ShortUrl.Domain.Entities;
using ShortUrl.Domain.Interfaces;

namespace ShortUrl.Application.Services
{
    public class ShortUrlService : IShortUrlService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private const string BASE_URL = "short.ly";

        public ShortUrlService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShortUrlDto>> GetAllAsync()
        {
            var urls = await _uow.ShortUrls.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<ShortUrlDto>>(urls).ToList();

            foreach (var dto in dtos)
            {
                dto.ShortUrl = $"{BASE_URL}/{dto.ShortCode}";
            }

            return dtos;
        }

        public async Task<ShortUrlDto> CreateAsync(CreateShortUrlDto dto, int userId, bool isAdmin)
        {
            if (await _uow.ShortUrls.ExistsAsync(dto.OriginalUrl))
                throw new InvalidOperationException("URL already exists");

            var entity = new ShortUrls
            {
                OriginalUrl = dto.OriginalUrl,
                CreatedByUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.ShortUrls.AddAsync(entity);
            await _uow.SaveChangesAsync();

            entity.ShortCode = BaseEncoder.Encode(entity.Id);
            await _uow.SaveChangesAsync();

            var result = _mapper.Map<ShortUrlDto>(entity);
            result.ShortUrl = $"{BASE_URL}/{entity.ShortCode}";

            return result;
        }

        public async Task DeleteAsync(int id, int userId, bool isAdmin)
        {
            var url = await _uow.ShortUrls.GetByIdAsync(id)
                ?? throw new KeyNotFoundException();

            if (!isAdmin && url.CreatedByUserId != userId)
                throw new UnauthorizedAccessException();

            _uow.ShortUrls.Remove(url);
            await _uow.SaveChangesAsync();
        }

        public async Task<string> ResolveAsync(string shortCode)
        {
            var url = await _uow.ShortUrls.GetByShortCodeAsync(shortCode)
                ?? throw new KeyNotFoundException();

            url.RedirectCount++;
            await _uow.SaveChangesAsync();

            return url.OriginalUrl;
        }
    }
}
