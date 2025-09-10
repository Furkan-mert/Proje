using EntityLayer.Concrete;
using Microsoft.IdentityModel.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Proje.Models
{
    public class NoteViewModel
    {
        [Required(ErrorMessage = "Lütfen bir tarih seçin.")]
        [DataType(DataType.Date)]
        public DateTime NoteDate { get; set; } = DateTime.Today;

        [StringLength(1000, ErrorMessage = "Not metni en fazla 1000 karakter olabilir.")]
        public string NoteText { get; set; } = string.Empty;

        public List<Note> Last7DaysNotes { get; internal set; }= [];    // Yeni eklenen yöntemle boş liste olarak başlatma
    }
}
