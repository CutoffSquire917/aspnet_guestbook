using System.ComponentModel.DataAnnotations;

namespace aspnet_guestbook.Web.ViewModels
{
	public class LoginViewModel
	{
		[Required]
		[RegularExpression(@"^[A-z0-9_]{5,20}$", ErrorMessage = "The Nickname is incorrect")]
		[Display(Name = "Nickname")]
		public string Username { get; set; } = null!;

		[Required]
		[DataType(DataType.Password, ErrorMessage = "The Password is incorrect")]
		[StringLength(20, MinimumLength = 8, ErrorMessage = "The Password is too short")]
		public string Password { get; set; } = null!;
	}
}
