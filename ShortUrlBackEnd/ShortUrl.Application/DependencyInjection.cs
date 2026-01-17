using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using ShortUrl.Application.Interfaces;
using ShortUrl.Application.Services;

namespace ShortUrl.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(DependencyInjection).Assembly);

            services.AddScoped<IShortUrlService, ShortUrlService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
