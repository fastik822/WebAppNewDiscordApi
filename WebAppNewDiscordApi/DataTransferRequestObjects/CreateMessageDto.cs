using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.DataTransferRequestObjects
{
    public class CreateMessageDto
    {
        [Required]
        public int ChatId { get; set; }

        [Required]
        public int SenderId { get; set; }

        [Required(ErrorMessage = "Сообщение не может быть пустым")]
        [StringLength(1024, ErrorMessage = "Сообщение не может быть длиннее 1024 символов")]
        public string Content { get; set; } = string.Empty;
    }
}
