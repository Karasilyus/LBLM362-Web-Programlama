namespace CourseRegistrationMvc.Models
{
    public class CourseModel
    {
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
        public string? Instructor { get; set; }
        public int Capacity { get; set; }
    }
}