using System;
using System.ComponentModel.DataAnnotations;

namespace SecurePass_AI.Models
{
    public class PasswordEntry
    {
        public int Id { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public bool IsBreached { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Strength { get; internal set; }
        public bool Breached { get; internal set; }
        [MaxLength(64)]
        public string HashForCheck { get; set; }
    }
}