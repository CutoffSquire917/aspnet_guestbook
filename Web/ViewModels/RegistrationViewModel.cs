using aspnet_guestbook.Web.Annotations;
using System.ComponentModel.DataAnnotations;

namespace aspnet_guestbook.Web.ViewModels
{
	public class RegistrationViewModel
	{
		[Required]
		[RegularExpression(@"^[A-z0-9_]{5,20}$", ErrorMessage = "Wrong nickname")]
		[Display(Name = "Nickname")]
		public string Username { get; set; } = null!;

		[Required]
		[DataType(DataType.EmailAddress, ErrorMessage = "Wrong email")]
		public string Email { get; set; } = null!;

		[Required]
		[DataType(DataType.Password, ErrorMessage = "Wrong password")]
		[StringLength(20, MinimumLength = 8, ErrorMessage = "The Password is too short")]
		public string Password { get; set; } = null!;

		[Required]
		[DataType(DataType.Password, ErrorMessage = "Wrong password")]
		[StringLength(20, MinimumLength = 8, ErrorMessage = "The Password is too short")]
		[Compare("Password", ErrorMessage = "Passwords doesn't compare")]
		public string ConfirmPassword { get; set; } = null!;

		[AllowedExtensions(["jpg", "jpeg", "png", "webp"], ErrorMessage = "This file extension is not allowed")]
		[MaxFileSize(8 * 1024 * 1024, ErrorMessage = "File is too big")]
		[Display(Name = "Avatar")]
		public IFormFile? ImageFile { get; set; }
	}
}
