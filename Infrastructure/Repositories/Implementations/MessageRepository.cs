using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Domain.Entities;
using aspnet_guestbook.Infrastructure.Data;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace aspnet_guestbook.Infrastructure.Repositories.Implementations
{
    public class MessageRepository : IMessage
    {
		private readonly ApplicationContext _context;

		public MessageRepository ( ApplicationContext context )
		{
			_context = context;
		}

		public async Task AddMessageAsync ( Message message )
        {
			if(message.Account != null)
			{
				_context.Attach(message.Account);
			}
			await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();
        }
        public async Task EditMessageAsync ( Message message )
        {
            if (message.Account != null)
            {
                _context.Attach(message.Account);
            }
			_context.Messages.Update(message);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteMessageAsync ( Message message )
        {
            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();
        }

        public async Task<Message?> GetMessageAsync ( int id )
        {
            return await _context.Messages.FirstOrDefaultAsync(e => e.Id == id) ?? null;
        }

        public async Task<PagedResult<Message>> GetAllMessagesAsync ( int page, int pageSize = 40 )
        {
			var items = await _context.Messages.OrderBy(m => m.CreatedAt).Skip(page * pageSize).Take(pageSize).Include(m => m.Account).AsNoTracking().ToListAsync();
            return new PagedResult<Message>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = await _context.Messages.CountAsync()
            };
		}
		public async Task<PagedResult<Message>> GetAllMessagesAsync ( (int expectedPage, int pageSize) pagedResult )
		{
			int page = pagedResult.expectedPage;
            int pageSize = pagedResult.pageSize;

			var items = await _context.Messages.OrderBy(m => m.CreatedAt).Skip(page * pageSize).Take(pageSize).Include(m => m.Account).AsNoTracking().ToListAsync();
			return new PagedResult<Message>
			{
				Items = items,
				Page = page,
				PageSize = pageSize,
				TotalCount = await _context.Messages.CountAsync()
			};
		}
	}
}
