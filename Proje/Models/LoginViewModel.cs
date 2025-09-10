namespace Proje.Models
{
    using System.ComponentModel.DataAnnotations;

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Lütfen e-posta adresinizi girin.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }=string.Empty;

        [Required(ErrorMessage = "Lütfen parolanızı girin.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }=string.Empty;

        public bool RememberMe { get; set; }
    }
}
