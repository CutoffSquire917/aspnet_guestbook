using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Domain.Entities;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;

namespace aspnet_guestbook.Application.Services.Implementations
{
	public class MessageService : IMessageService
	{
		private readonly IAccount _accountRepository;
		private readonly IMessage _messageRepository;

		public MessageService ( IAccount accountRepository, IMessage messageRepository )
		{
			_accountRepository = accountRepository;
			_messageRepository = messageRepository;
		}

		public async Task WriteMessage ( string text, int accountId )
		{
			if (await _accountRepository.GetAccountAsync(accountId) != null)
			{
				var message = new Message
				{
					Text = text,
					AccountId = accountId
				};
				try
				{
					await _messageRepository.AddMessageAsync(message);
				}
				catch(Exception ex) { }
			}
		}

		public async Task EditMessage ( string text, int messageId )
		{
			var message = await _messageRepository.GetMessageAsync(messageId);
			if (message != null)
			{
				message.Text = text;
				try
				{
					await _messageRepository.EditMessageAsync(message);
				}
				catch(Exception ex) { }
			}
		}

		public async Task DeleteMessage ( int messageId )
		{
			var message = await _messageRepository.GetMessageAsync(messageId);
			if (message != null)
			{
				try
				{
					await _messageRepository.DeleteMessageAsync(message);
				}
				catch(Exception ex) { }
			}
		}

		public async Task<PagedResult<Message>> LoadMessages ( int page )
		{
			return await _messageRepository.GetAllMessagesAsync(page >= 0 ? page : 0);
		}
	}
}
