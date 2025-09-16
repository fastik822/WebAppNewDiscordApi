using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using WebAppNewDiscordApi.Data;
using WebAppNewDiscordApi.Entities;
using System.Net.Mail;

namespace WebAppNewDiscordApi.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        private string GenerateRandomPassword(int length = 10)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var rnd = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());
        }

        public async Task<User?> GetUserAsync(string identifier, string password)
        {
            string hashed = HashPassword(password);

            return await _context.Users
                .FirstOrDefaultAsync(u =>
                    (u.Email == identifier || u.Phone == identifier) &&
                    u.Password == hashed);
        }

        public async Task<User> RegisterNewUserAsync(string fio, string? email, string login, string? phone, string password, bool isEmailConfirmed)
        {
            var user = new User
            {
                Fio = fio,
                Email = email ?? string.Empty,
                Login = login,
                Phone = phone ?? string.Empty,
                Password = HashPassword(password),
                IsEmailConfirmed = isEmailConfirmed,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> ResetPasswordAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            string newPassword = GenerateRandomPassword();
            user.Password = HashPassword(newPassword);

            await _context.SaveChangesAsync();

            // Send email (⚠️ configure your SMTP settings here)
            try
            {
                using var smtp = new SmtpClient("smtp.yourserver.com") // e.g. smtp.gmail.com
                {
                    Port = 587,
                    Credentials = new System.Net.NetworkCredential("yourEmail@example.com", "yourEmailPassword"),
                    EnableSsl = true,
                };

                var mail = new MailMessage("yourEmail@example.com", email)
                {
                    Subject = "Password reset",
                    Body = $"Your new temporary password is: {newPassword}"
                };

                await smtp.SendMailAsync(mail);
            }
            catch
            {
                // For testing, we can just log to console
                Console.WriteLine($"[DEBUG] New password for {email}: {newPassword}");
            }

            return true;
        }
    }
}
