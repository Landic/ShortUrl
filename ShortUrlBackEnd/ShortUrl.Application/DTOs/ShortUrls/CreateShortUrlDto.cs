using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShortUrl.Application.DTOs.ShortUrls
{
    public class CreateShortUrlDto
    {
        public string OriginalUrl { get; set; } = null!;
    }
}
