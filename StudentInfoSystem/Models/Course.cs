namespace StudentInfoSystem.Models{

    public class Course
    {
        public int Id{get;set;}
        public string CourseName{get;set;}
        public int Credit{get;set;}
        public string InstructorName{get;set;}
        
        // Navigation Property
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}