using Microsoft.AspNetCore.Mvc;
using aspnet_guestbook.Application.Services.Interfaces;
using aspnet_guestbook.Web.ViewModels;

namespace aspnet_guestbook.Web.Controllers
{
	public class RegistrationController : Controller
	{
		private readonly IAccountService _accountService;

		public RegistrationController ( IAccountService service )
		{
			_accountService = service;
		}

		public IActionResult Create ( )
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create ( RegistrationViewModel login )
		{
			if(ModelState.IsValid)
			{
				if ((await _accountService.Registration(login.Username, login.Password, login.Email, login.ImageFile)).Success)
				{
					HttpContext.Session.SetString("login", login.Username);
					return RedirectToAction("Index", "Home");
				}
			}
			return View(login);
		}
	}
}