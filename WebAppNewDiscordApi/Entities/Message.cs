using System;
using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.Entities
{
    public class Message
    {
        [Key] // первичный ключ
        public int Id { get; set; }

        [Required]
        public int ChatId { get; set; }
        public Chat Chat { get; set; }

        [Required]
        public int SenderId { get; set; }
        public User Sender { get; set; }

        [Required(ErrorMessage = "Сообщение не может быть пустым")]
        [StringLength(1024, ErrorMessage = "Сообщение не может быть длиннее 1024 символов")]
        public string Content { get; set; } = string.Empty;

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
