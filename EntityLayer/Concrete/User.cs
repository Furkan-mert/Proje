using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EntityLayer.Concrete // Sizin projenizdeki namespace
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }= string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }= string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty; // Tipi 'string' olmalı

        [Required]
        public string PasswordHash { get; set; }= string.Empty; // Parola hash'i

        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        
        public ICollection<Goal> Goals { get; set; } = new List<Goal>();
        public ICollection<DailyLog> DailyLogs { get; set; } = new List<DailyLog>();
        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
