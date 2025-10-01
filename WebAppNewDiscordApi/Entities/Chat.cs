using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebAppNewDiscordApi.Entities
{
    public class Chat
    {
        [Key] // первичный ключ
        public int Id { get; set; }

        [Required]
        public bool IsGroup { get; set; } = false;

        [StringLength(64, ErrorMessage = "Название чата не может быть длиннее 64 символов")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Навигационные свойства
        public ICollection<ChatUser> ChatUsers { get; set; } = new List<ChatUser>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
