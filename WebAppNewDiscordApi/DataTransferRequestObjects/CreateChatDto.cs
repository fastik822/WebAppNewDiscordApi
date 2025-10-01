using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.DataTransferRequestObjects
{
    public class CreateChatDto
    {
        [Required]
        public int User1Id { get; set; }

        [Required]
        public int User2Id { get; set; }
    }
}
