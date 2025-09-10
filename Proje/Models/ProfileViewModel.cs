using System.ComponentModel.DataAnnotations;
using System;

namespace Proje.Models
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Lütfen adınızı girin.")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Lütfen soyadınızı girin.")]
        public string LastName { get; set; } = string.Empty;   
        [Required(ErrorMessage = "Lütfen e-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen Doğum Tarinizi girin.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Parolalar eşleşmiyor.")]
        public string? ConfirmNewPassword { get; set; }
    }
}
