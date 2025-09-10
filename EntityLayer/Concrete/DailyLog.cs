using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    public class DailyLog
    {   

        [Key]
        public int Id { get; set; }
        public int UserId { get; set; } // Foreign Key
       
        public DateTime LogDate { get; set; }

        public bool Brushed { get; set; }
        public bool Flossed { get; set; }
        public bool Rinsed { get; set; }

       
                
        public User User { get; set; }= null!;
    }
}
