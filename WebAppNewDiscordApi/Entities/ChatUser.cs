using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppNewDiscordApi.Entities
{
    public class ChatUser
    {
        [Key, Column(Order = 0)]
        public int ChatId { get; set; }
        public Chat Chat { get; set; }

        [Key, Column(Order = 1)]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
