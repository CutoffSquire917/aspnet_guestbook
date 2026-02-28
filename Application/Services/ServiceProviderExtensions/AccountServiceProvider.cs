using aspnet_guestbook.Application.Services.Implementations;
using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Infrastructure.Repositories.Implementations;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;
using aspnet_guestbook.Infrastructure.Security.Implementations;
using aspnet_guestbook.Infrastructure.Security.Interfaces;

namespace aspnet_guestbook.Application.Services.ServiceProviderExtensions
{
	public static class AccountServiceProvider
	{
		public static void AddAccountService ( this IServiceCollection services )
		{
			services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();
			services.AddScoped<IAccountService, AccountService>();
			services.AddScoped<IAccount, AccountRepository>();
		}
	}
}
