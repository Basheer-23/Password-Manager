using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using SecurePass_AI.Data;
using SecurePass_AI.Models;

namespace SecurePass_AI.Services
{
    public class PasswordService
    {
        private readonly HashSet<string> breachedPasswords;
        private readonly AppDbContext _db;

        public PasswordService(AppDbContext db)
        {
            _db = db;

            breachedPasswords = File.Exists("wwwroot/wordlists/rockyou.txt")
                ? File.ReadLines("wwwroot/wordlists/rockyou.txt").ToHashSet()
                : new HashSet<string>();
        }

        // تحليل قوة كلمة المرور
        public string AnalyzePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Weak";

            int score = 0;
            if (password.Length >= 8) score++;
            if (password.Any(char.IsUpper)) score++;
            if (password.Any(char.IsDigit)) score++;
            if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;

            return score switch
            {
                <= 2 => "Weak",
                3 => "Medium",
                _ => "Strong"
            };
        }

        // توليد Hash للتحقق من التكرار (بدون Salt)
        private string GetHashForDuplicateCheck(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // Hash آمن مع Salt للتخزين الفعلي
        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = new byte[32];

            Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                hash,
                10000,
                HashAlgorithmName.SHA256
            );

            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        // تخزين كلمة المرور مع منع التكرار
        public void SavePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return;

            var checkHash = GetHashForDuplicateCheck(password);

            // منع التكرار
            if (_db.Passwords.Any(p => p.HashForCheck == checkHash))
                return;

            var entry = new PasswordEntry
            {
                PasswordHash = HashPassword(password),
                HashForCheck = checkHash,
                Strength = AnalyzePassword(password),
                Breached = IsBreached(password),
                CreatedAt = DateTime.Now
            };

            _db.Passwords.Add(entry);
            _db.SaveChanges();
        }

        // فحص كلمة المرور
        public bool IsBreached(string password) => breachedPasswords.Contains(password);

        // CRUD
        public List<PasswordEntry> GetAllPasswords() =>
            _db.Passwords.OrderByDescending(p => p.CreatedAt).ToList();

        public PasswordEntry GetById(int id) =>
            _db.Passwords.FirstOrDefault(p => p.Id == id);

        public void Delete(int id)
        {
            var item = GetById(id);
            if (item != null)
            {
                _db.Passwords.Remove(item);
                _db.SaveChanges();
            }
        }

        public void Update(PasswordEntry entry)
        {
            var existing = GetById(entry.Id);
            if (existing == null) return;

            existing.Strength = entry.Strength;
            existing.Breached = entry.Breached;

            _db.SaveChanges();
        }

        // Secure Random Password Generator
        public string GeneratePassword(int length = 12)
        {
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string digits = "0123456789";
            const string symbols = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            var allChars = lower + upper + digits + symbols;
            var password = new StringBuilder();

            password.Append(lower[RandomNumberGenerator.GetInt32(lower.Length)]);
            password.Append(upper[RandomNumberGenerator.GetInt32(upper.Length)]);
            password.Append(digits[RandomNumberGenerator.GetInt32(digits.Length)]);
            password.Append(symbols[RandomNumberGenerator.GetInt32(symbols.Length)]);

            for (int i = password.Length; i < length; i++)
                password.Append(allChars[RandomNumberGenerator.GetInt32(allChars.Length)]);

            return new string(password.ToString().ToCharArray()
                .OrderBy(x => RandomNumberGenerator.GetInt32(int.MaxValue)).ToArray());
        }
    }
}