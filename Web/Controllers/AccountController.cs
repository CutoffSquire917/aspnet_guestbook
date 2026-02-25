using aspnet_guestbook.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace aspnet_guestbook.Web.Controllers
{
	public class AccountController : Controller
	{
		private readonly IAccountService _accountService;

		public AccountController ( IAccountService service )
		{
			_accountService = service;
		}

		public IActionResult Index ( )
		{
			return View();
		}

		public async Task<IActionResult> Details ( )
		{
			var accountUsername = HttpContext.Session.GetString("login");
			if(accountUsername == null)
			{
				return RedirectToAction("Index", "Account");
			}
			return View(await _accountService.GetAccountInfo(accountUsername));
		}

		public IActionResult Logout ( )
		{
			HttpContext.Session.Clear();
			return RedirectToAction("Index", "Account");
		}
	}
}
