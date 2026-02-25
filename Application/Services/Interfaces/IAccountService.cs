using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Domain.Entities;

namespace aspnet_guestbook.Application.Services.Interfaces
{
	public interface IAccountService
	{
		Task<Result> Login ( string username, string password );
		Task<Result> Registration ( string username, string password, string email, IFormFile? avatar = null );
		Task<Account?> GetAccountInfo ( string username );
	}
}
