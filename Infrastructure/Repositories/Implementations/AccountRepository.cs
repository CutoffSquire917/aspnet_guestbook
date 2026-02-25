using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Domain.Entities;
using aspnet_guestbook.Infrastructure.Data;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace aspnet_guestbook.Infrastructure.Repositories.Implementations
{
    public class AccountRepository : IAccount
    {
		private readonly ApplicationContext _context;

		public AccountRepository ( ApplicationContext context )
		{
			_context = context;
		}

		public async Task AddAccountAsync ( Account account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }
        public async Task EditAccountAsync ( Account account )
        {
			_context.Accounts.Update(account);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAccountAsync ( Account account )
        {
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }

        public async Task<Account?> GetAccountAsync ( int id )
        {
            return await _context.Accounts.FirstOrDefaultAsync(e => e.Id == id) ?? null;
        }
		public async Task<Account?> GetAccountAsync ( string username )
		{
			return await _context.Accounts.FirstOrDefaultAsync(e => e.Username == username) ?? null;
		}

		public async Task<PagedResult<Account>> GetAllAccountsAsync ( int page, int pageSize = 20 )
        {
			var items = await _context.Accounts.Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
            return new PagedResult<Account>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = await _context.Accounts.CountAsync()
            };
		}
		public async Task<PagedResult<Account>> GetAllAccountsAsync ( (int, int) pagedResult )
		{
			int page = pagedResult.Item1;
            int pageSize = pagedResult.Item2;

			var items = await _context.Accounts.Skip(page * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
			return new PagedResult<Account>
			{
				Items = items,
				Page = page,
				PageSize = pageSize,
				TotalCount = await _context.Accounts.CountAsync()
			};
		}
	}
}
