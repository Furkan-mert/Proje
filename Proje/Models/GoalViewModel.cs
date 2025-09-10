using System.ComponentModel.DataAnnotations;

namespace Proje.Models
{
    public class GoalViewModel
    {
        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Periyot seçimi zorunludur.")]
        public string Period { get; set; } = string.Empty;

        [Required(ErrorMessage = "Önem derecesi seçimi zorunludur.")]
        public string Importance { get; set; } = string.Empty;
    }
}