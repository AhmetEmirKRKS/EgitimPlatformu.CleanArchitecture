using System.ComponentModel.DataAnnotations;

namespace EgitimPlatformu.Application.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "kullanıcı adı zorunludur")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur")]
        public string Password { get; set; } = string.Empty;
    }
}