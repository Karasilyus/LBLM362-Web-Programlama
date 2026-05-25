using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationMvc.Models
{
    public class StudentRegistrationModel
    {
        [Required(ErrorMessage = "Öğrenci Adı zorunludur.")]
        public string? StudentName { get; set; }

        [Required(ErrorMessage = "Öğrenci Numarası zorunludur.")]
        public string? StudentNumber { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Lütfen bir ders seçiniz.")]
        public int? SelectedCourseId { get; set; }

        // Onay sayfasında seçilen dersin detaylarını göstermek için kullanılacak
        public CourseModel? SelectedCourse { get; set; }
    }
}