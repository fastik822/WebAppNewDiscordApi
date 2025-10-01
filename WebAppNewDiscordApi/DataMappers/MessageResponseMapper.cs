using WebAppNewDiscordApi.Entities;
using WebAppNewDiscordApi.DataTransferResponseObjects;

namespace WebAppNewDiscordApi.DataMappers
{
    public static class MessageResponseMapper
    {
        public static MessageResponseDto MapToDto(Message message)
        {
            return new MessageResponseDto
            {
                Id = message.Id,
                ChatId = message.ChatId,
                SenderId = message.SenderId,
                SenderLogin = message.Sender?.Login ?? "Unknown",
                Content = message.Content,
                Timestamp = message.Timestamp
            };
        }
    }
}
