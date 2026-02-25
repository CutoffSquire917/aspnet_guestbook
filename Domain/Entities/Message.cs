using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace aspnet_guestbook.Domain.Entities
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

		public int? AccountId { get; set; }

		[ForeignKey(nameof(AccountId))]
		public Account? Account { get; set; }

		[StringLength(180)]
        public string Text { get; set; } = null!;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}