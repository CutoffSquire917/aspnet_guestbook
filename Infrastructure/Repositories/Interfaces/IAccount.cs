using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Domain.Entities;

namespace aspnet_guestbook.Infrastructure.Repositories.Interfaces
{
    public interface IAccount
    {
		Task AddAccountAsync ( Account account );
		Task EditAccountAsync ( Account account );
		Task DeleteAccountAsync ( Account account );

        Task<Account?> GetAccountAsync ( int id);
        Task<Account?> GetAccountAsync ( string username);

		Task<PagedResult<Account>> GetAllAccountsAsync ( int page, int pageSize = 20 );
		Task<PagedResult<Account>> GetAllAccountsAsync ( (int, int) pagedResult );
	}
}
