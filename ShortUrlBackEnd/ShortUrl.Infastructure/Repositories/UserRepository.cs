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
    public class UserRepository : IUserRepository
    {
        private readonly ShortUrlDbContext _context;

        public UserRepository(ShortUrlDbContext context)
        {
            _context = context;
        }

        public Task<User?> GetByUserNameAsync(string userName)
        {
            return _context.Users
                .Include(x => x.ShortUrls)
                .FirstOrDefaultAsync(x => x.Name == userName);
        }

        public Task<User?> GetByIdAsync(int id)
        {
            return _context.Users.FindAsync(id).AsTask();
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }
    }
}
