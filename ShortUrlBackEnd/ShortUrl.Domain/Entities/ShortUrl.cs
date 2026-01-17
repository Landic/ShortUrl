using System;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using ShortUrl.Domain.Common;

namespace ShortUrl.Domain.Entities
{
    public class ShortUrls : BaseEntity
    {
        public string OriginalUrl { get; set; } = null!;
        public string? ShortCode { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int RedirectCount { get; set; }
        public int CreatedByUserId { get; set; }
        public User CreatedBy { get; set; } = null!;
    }
}
