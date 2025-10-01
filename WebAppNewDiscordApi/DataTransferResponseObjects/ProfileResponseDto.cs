namespace WebAppNewDiscordApi.DataTransferResponseObjects
{
    public class ProfileResponseDto
    {
        public int Id { get; set; }
        public string Fio { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsEmailConfirmed { get; set; }

        // new profile fields
        public string? DisplayName { get; set; }
        public string? Status { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
