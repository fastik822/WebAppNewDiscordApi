using WebAppNewDiscordApi.Entities;
using WebAppNewDiscordApi.DataTransferResponseObjects;

namespace WebAppNewDiscordApi.DataMappers
{
    public static class ProfileResponseMapper
    {
        public static ProfileResponseDto MapToDto(User user)
        {
            return new ProfileResponseDto
            {
                Id = user.Id,
                Fio = user.Fio,
                Login = user.Login,
                Email = user.Email,
                Phone = user.Phone,
                IsEmailConfirmed = user.IsEmailConfirmed,

                // new mappings
                DisplayName = user.DisplayName,
                Status = user.Status,
                AvatarUrl = user.AvatarUrl
            };
        }
    }
}
