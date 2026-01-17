using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShortUrl.Domain.Entities;
using ShortUrl.Domain.Enums;

namespace ShortUrl.Infastructure.Data
{
    public class ShortUrlDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<ShortUrls> ShortUrls => Set<ShortUrls>();

        public ShortUrlDbContext(DbContextOptions<ShortUrlDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // USER
            modelBuilder.Entity<User>(builder =>
            {
                builder.HasKey(x => x.Id);

                builder.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.HasIndex(x => x.Name)
                    .IsUnique();

                builder.Property(x => x.PasswordHash)
                    .IsRequired();

                builder.Property(x => x.Role)
                    .IsRequired();

                builder.HasMany(x => x.ShortUrls)
                    .WithOne(x => x.CreatedBy)
                    .HasForeignKey(x => x.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // SHORT URL
            modelBuilder.Entity<ShortUrls>(builder =>
            {
                builder.HasKey(x => x.Id);

                builder.Property(x => x.OriginalUrl)
                    .IsRequired();

                builder.Property(x => x.ShortCode)
                    .IsRequired(false);

                builder.HasIndex(x => x.OriginalUrl)
                    .IsUnique();

                builder.HasIndex(x => x.ShortCode)
                    .IsUnique();

                builder.Property(x => x.CreatedAt)
                    .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
