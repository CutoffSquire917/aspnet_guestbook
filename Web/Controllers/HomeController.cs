using Microsoft.AspNetCore.Mvc;
using aspnet_guestbook.Domain.Entities;
using aspnet_guestbook.Web.ViewModels;
using aspnet_guestbook.Application.Services.Interfaces;

namespace aspnet_guestbook.Web.Controllers
{
	public class HomeController : Controller
	{
		private readonly IMessageService _messageService;

		private readonly IAccountService _accountService;

		public HomeController ( IMessageService messageService, IAccountService accountService )
		{
			_messageService = messageService;
			_accountService = accountService;
		}


		public async Task<IActionResult> Index ( )
		{

			ViewBag.Messages = await _messageService.LoadMessages(0);

			var accountUsername = HttpContext.Session.GetString("login");
			ViewBag.User = accountUsername == null ? null : await _accountService.GetAccountInfo(accountUsername);

			return View( );
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create ( MessageViewModel message )
		{
			var accountUsername = HttpContext.Session.GetString("login");
			var account = null as Account;
			if(accountUsername != null)
				account = await _accountService.GetAccountInfo(accountUsername);

			if(ModelState.IsValid && account != null)
			{
				await _messageService.WriteMessage(message.Text, account.Id);
				return RedirectToAction("Index");
			}
			return RedirectToAction("Index");
		}
	}
}

