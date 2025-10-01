using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.DataTransferRequestObjects
{
    public class UpdateAvatarDto
    {
        [Required]
        public int UserId { get; set; }

        public string AvatarUrl { get; set; } = string.Empty;
    }
}
