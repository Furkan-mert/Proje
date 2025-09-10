using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    public class Note
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; } 
        public string NoteText { get; set; } = string.Empty;
        public string? ImagePath { get; set; } 
        public DateTime CreatedDate { get; set; }   

        public User User { get; set; } = null!;
    }
}