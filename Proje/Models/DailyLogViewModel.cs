using EntityLayer.Concrete;
using Microsoft.IdentityModel.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Proje.Models
{
    public class DailyLogViewModel
    {
       

        [Required(ErrorMessage = "Lütfen bir tarih seçin.")]
        [DataType(DataType.Date)]
        public DateTime DateToLog { get; set; } = DateTime.Today;

        public bool Brushed { get; set; }

        public bool Flossed { get; set; }

        public bool Rinsed { get; set; }
     

        public List<DailyLog> Last7DaysLogs { get; set; } = []; // Yeni eklenen yöntemle boş liste olarak başlatma
        
    }
}