using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShortUrl.Domain.Common;
using ShortUrl.Domain.Enums;

namespace ShortUrl.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public ICollection<ShortUrls> ShortUrls { get; set; } = new List<ShortUrls>();
    }
}
