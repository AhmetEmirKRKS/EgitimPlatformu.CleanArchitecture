using System.ComponentModel.DataAnnotations;

namespace EgitimPlatformu.Application.DTOs
{
    public class UpdateCourseDto 
    {
        [Required(ErrorMessage = "Kurs başlığı zorunludur")]
        [StringLength(35, MinimumLength = 5, ErrorMessage = "Başlık 5 ile 100 karakter arasında olmalıdır")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakterden oluşmalıdıır")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fiyat zorunludur")]
        [Range(0, 99999.99, ErrorMessage = "Fiyat 0'dan büyük veya eşit olmalıdır ")]
        public decimal Price { get; set; }
    }
}
