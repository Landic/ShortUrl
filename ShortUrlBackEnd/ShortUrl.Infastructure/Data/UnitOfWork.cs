using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShortUrl.Domain.Interfaces;
using ShortUrl.Infastructure.Repositories;

namespace ShortUrl.Infastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShortUrlDbContext _context;

        public IUserRepository Users { get; }
        public IShortUrlRepository ShortUrls { get; }

        public UnitOfWork(ShortUrlDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            ShortUrls = new ShortUrlRepository(context);
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
