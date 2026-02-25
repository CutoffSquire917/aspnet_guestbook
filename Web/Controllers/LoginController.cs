using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace aspnet_guestbook.Web.Controllers
{
	public class LoginController : Controller
	{
		private readonly IAccountService _accountService;

		public LoginController ( IAccountService service )
		{
			_accountService = service;
		}

		public IActionResult Create ( )
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create ( LoginViewModel login )
		{
			if(ModelState.IsValid)
			{
				var result = await _accountService.Login(login.Username, login.Password);
				if (result.Success)
				{
					HttpContext.Session.SetString("login", login.Username);
					return RedirectToAction("Index", "Home");
				}
				else
				{
					ModelState.AddModelError(string.Empty, result.Error ?? "An error occurred during login");
				}
			}
			return View(login);
		}
	}
}