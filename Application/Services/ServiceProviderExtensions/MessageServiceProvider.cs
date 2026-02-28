using aspnet_guestbook.Application.Services.Implementations;
using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Infrastructure.Repositories.Implementations;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;

namespace aspnet_guestbook.Application.Services.ServiceProviderExtensions
{
	public static class MessageServiceProvider
	{
		public static void AddMessageService ( this IServiceCollection services )
		{
			services.AddScoped<IMessageService, MessageService>();
			services.AddScoped<IMessage, MessageRepository>();
		}
	}
}
