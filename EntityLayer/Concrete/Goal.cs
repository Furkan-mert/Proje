using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    public class Goal
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; } // Foreign Key
        public string Title { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
        public string Importance { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public static implicit operator Goal(DailyLog v)
        {
            throw new NotImplementedException();
        }

        public User User { get; set; } = null!;
    }
}
