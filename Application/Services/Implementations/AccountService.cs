using aspnet_guestbook.Application.Common;
using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Domain.Entities;
using aspnet_guestbook.Infrastructure.Repositories.Interfaces;
using aspnet_guestbook.Infrastructure.Security.Interfaces;
using Microsoft.Data.SqlClient;

namespace aspnet_guestbook.Application.Services.Implementations
{
	public class AccountService : IAccountService
	{
		private readonly IAccount _accountRepository;
		private readonly IPasswordHasher _hasher;

		public AccountService ( IAccount accountRepository, IPasswordHasher hasher )
		{
			_accountRepository = accountRepository;
			_hasher = hasher;
		}

		public async Task<Result> Login ( string username, string password )
		{
			var account = await _accountRepository.GetAccountAsync(username);
			if(account == null)
			{
				return Result.Fail("Wrong Nickname or Password");
			}
			if (_hasher.VerifyPassword(password, account.PasswordHash))
			{
				return Result.Ok();
			}
			return Result.Fail("Wrong Nickname or Password");
		}

		public async Task<Result> Registration ( string username, string password, string email, IFormFile? avatar = null )
		{
			if ((await _accountRepository.GetAccountAsync(username)) != null)
			{
				return await Login(username, password);
			}
			var account = new Account
			{
				Username = username,
				PasswordHash = _hasher.HashPassword(password),
				Email = email,
				AvatarPath = (avatar != null ? (await ImagePicker.SaveImage(avatar)) : ImagePicker.GetRandomDefaultAvatar()),
			};
			try
			{
				await _accountRepository.AddAccountAsync(account);
			}
			catch(SqlException ex)
			{
				if(ex.Number == 2627 || ex.Number == 2601)
				{
					return Result.Fail("Nickname must be unique");
				}
				else
				{
					return Result.Fail("Database error");
				}
			}
			catch(Exception ex)
			{
				return Result.Fail("Server error");
			}
			return Result.Ok();
		}

		public async Task<Account?> GetAccountInfo ( string username )
		{
			return await _accountRepository.GetAccountAsync(username);
		}
	}
}
