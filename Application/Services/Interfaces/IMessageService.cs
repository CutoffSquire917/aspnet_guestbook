using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Domain.Entities;

namespace aspnet_guestbook.Application.Services.Interfaces
{
	public interface IMessageService
	{
		Task WriteMessage ( string text, int accountId );

		Task EditMessage ( string text, int messageId );

		Task DeleteMessage ( int messageId );

		Task<PagedResult<Message>> LoadMessages ( int page );
	}
}
