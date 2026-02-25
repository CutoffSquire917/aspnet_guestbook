using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Domain.Entities;

namespace aspnet_guestbook.Infrastructure.Repositories.Interfaces
{
    public interface IMessage
    {
		Task AddMessageAsync ( Message message );
		Task EditMessageAsync ( Message message );
		Task DeleteMessageAsync ( Message message );

        Task<Message?> GetMessageAsync ( int id );

		Task<PagedResult<Message>> GetAllMessagesAsync ( int page, int pageSize = 20 );
		Task<PagedResult<Message>> GetAllMessagesAsync ( (int expectedPage, int pageSize) pagedResult );
	}
}
