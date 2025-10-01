using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.DataTransferRequestObjects
{
    public class UpdateProfileDto
    {
        [Required]
        public int UserId { get; set; }

        [StringLength(128, ErrorMessage = "ФИО не может быть длиннее 128 символов")]
        public string? Fio { get; set; }

        [StringLength(16, ErrorMessage = "Логин не может быть длиннее 16 символов")]
        public string? Login { get; set; }

        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [StringLength(20)]
        public string? Phone { get; set; }

        public string? AvatarUrl { get; set; } // ссылка на картинку
    }
}
