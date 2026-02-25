using aspnet_guestbook.Application.Common;
using System.ComponentModel.DataAnnotations;

namespace aspnet_guestbook.Domain.Entities
{
    public class Account
    {
        [Key]
        public int Id { get; set; }

        public string Username { get; set; } = null!;

		[DataType(DataType.Password)]
		public string Password { get; set; } = null!;

		[DataType(DataType.EmailAddress)]
		public string Email { get; set; } = null!;

		public int ColorNumber { get; set; } = ColorPicker.GetRandomColorNumber();

		public DateTime CreatedAt { get; set; } = DateTime.Now;

		public string? AvatarPath { get; set; } = ImagePicker.GetRandomDefaultAvatar();
	}
}