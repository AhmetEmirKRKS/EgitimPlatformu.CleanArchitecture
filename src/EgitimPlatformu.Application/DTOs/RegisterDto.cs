using System.ComponentModel.DataAnnotations;

namespace EgitimPlatformu.Application.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Ad zorunludur")]
        public string FirstName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Soyad zorunludur")]
        public string LastName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail zorunludur")]
        [EmailAddress(ErrorMessage = "lütfen geçerli e-posta giriniz")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakterden oluşmalıdır")]
        public string Password { get; set; } = string.Empty;
    }
}
