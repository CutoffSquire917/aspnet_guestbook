using System.ComponentModel.DataAnnotations;

namespace aspnet_guestbook.Web.ViewModels
{
	public class MessageViewModel
	{
		public int? Id { get; set; }

		[Required]
		[StringLength(180)]
		public string Text { get; set; } = null!;

	}
}
