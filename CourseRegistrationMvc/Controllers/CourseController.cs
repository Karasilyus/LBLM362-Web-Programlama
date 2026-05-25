using Microsoft.AspNetCore.Mvc;
using CourseRegistrationMvc.Models;

namespace CourseRegistrationMvc.Controllers
{
    public class CourseController : Controller
    {
        // Dersleri geçici olarak bellekte (in-memory) tutuyoruz.
        private static List<CourseModel> _courses = new List<CourseModel>
        {
            new CourseModel { CourseId = 1, CourseName = "Web Programming", Instructor = "Dr. Smith", Capacity = 30 },
            new CourseModel { CourseId = 2, CourseName = "Data Structures", Instructor = "Dr. Brown", Capacity = 25 },
            new CourseModel { CourseId = 3, CourseName = "Artificial Intelligence", Instructor = "Dr. Taylor", Capacity = 20 },
            new CourseModel { CourseId = 4, CourseName = "Machine Learning", Instructor = "Dr. Efe", Capacity = 5 }
        };

        // Ders listesini gösterir
        public IActionResult Index()
        {
            return View(_courses);
        }

        // Kayıt formunu ekrana getirir
        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Courses = _courses;
            return View();
        }

        // Kayıt formunu doğrular ve işler
        [HttpPost]
        public IActionResult Register(StudentRegistrationModel model)
        {
            if (ModelState.IsValid)
            {
                var course = _courses.FirstOrDefault(c => c.CourseId == model.SelectedCourseId);
                
                // Seçilen dersin var olup olmadığını kontrol eder (Ek İstek)
                if (course == null)
                {
                    ModelState.AddModelError("SelectedCourseId", "Seçilen ders bulunamadı.");
                    ViewBag.Courses = _courses;
                    return View(model);
                }

                // Onay sayfası için seçilen dersi modele ekliyoruz
                model.SelectedCourse = course;
                
                return View("Confirmation", model);
            }

            // Model geçerli değilse formu hatalarla birlikte tekrar gösterir
            ViewBag.Courses = _courses;
            return View(model);
        }

        public IActionResult Confirmation()
        {
            return View();
        }
    }
}