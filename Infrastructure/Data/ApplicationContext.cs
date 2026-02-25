using aspnet_guestbook.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace aspnet_guestbook.Infrastructure.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Message> Messages { get; set; }

        public ApplicationContext ( DbContextOptions<ApplicationContext> options ) : base(options) { }

		protected override void OnModelCreating ( ModelBuilder modelBuilder )
        {

			modelBuilder.Entity<Account>(builder =>
			{
                builder.HasIndex(e => e.Username).IsUnique();
                builder.HasIndex(e => e.Email).IsUnique();
			});
        
        }
    }
}
