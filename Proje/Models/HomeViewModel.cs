using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EntityLayer.Concrete;

namespace Proje.Models
{
    public class HomeViewModel
    {
        public List<DailyLog> Last7DaysLogs { get; set; } = new List<DailyLog>();

        public DailyLogViewModel LogEntry { get; set; } = new DailyLogViewModel();
        public NoteViewModel NoteEntry { get; internal set; }
    }


}
