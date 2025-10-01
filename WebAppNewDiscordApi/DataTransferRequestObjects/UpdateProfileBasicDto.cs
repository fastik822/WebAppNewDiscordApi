using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.DataTransferRequestObjects
{
    public class UpdateProfileBasicDto
    {
        [Required]
        public int UserId { get; set; }

        public string? DisplayName { get; set; }
        public string? Status { get; set; }
    }
}
