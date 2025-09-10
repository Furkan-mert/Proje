using System.ComponentModel.DataAnnotations;

namespace Proje.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Lütfen adınızı girin.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen soyadınızı girin.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen e-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen doğum tarihinizi girin.")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Lütfen bir parola belirleyin.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen parolanızı tekrar girin.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Parolalar eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}