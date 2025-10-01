using System;

namespace WebAppNewDiscordApi.DataTransferResponseObjects
{
    public class MessageResponseDto
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public int SenderId { get; set; }
        public string SenderLogin { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
