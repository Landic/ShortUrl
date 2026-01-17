using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShortUrl.Application.DTOs.Auth
{
    public class LoginRequestDto
    {
        public string Name { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
