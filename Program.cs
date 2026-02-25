using aspnet_guestbook.Application.Services.Implementations;
using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Infrastructure.Data;
using aspnet_guestbook.Infrastructure.Repositories.Implementations;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace aspnet_guestbook
{
	public class Program
	{
		
		public static void Main ( string[] args )
		{

			var builder = WebApplication.CreateBuilder(args);

			builder.Services.AddDistributedMemoryCache();

			builder.Services.AddDbContext<ApplicationContext>(options =>
				options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
			);

			builder.Services.AddScoped<IAccountService, AccountService>();
			builder.Services.AddScoped<IAccount, AccountRepository>();

			builder.Services.AddScoped<IMessageService, MessageService>();
			builder.Services.AddScoped<IMessage, MessageRepository>();

			builder.Services.AddSession(options =>
			{
				options.IdleTimeout = TimeSpan.FromMinutes(10);
				options.Cookie.Name = "Session";
			});

			builder.Services.AddControllersWithViews().AddRazorOptions(options =>
			{
				options.ViewLocationFormats.Clear();

				options.ViewLocationFormats.Add("/Web/Views/{1}/{0}.cshtml");
				options.ViewLocationFormats.Add("/Web/Views/Shared/{0}.cshtml");
			});

			var app = builder.Build();

			using(var scope = app.Services.CreateScope())
			{
				var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

				var dbInit = new DbInit();
				dbInit.Init(context);
				Console.WriteLine("\n\tCreated!\n");
			}

			app.UseSession();

			app.UseStaticFiles();
			app.UseStatusCodePagesWithReExecute("/Error404");

			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Account}/{action=Index}");


			app.Run();

		}
	}
}
