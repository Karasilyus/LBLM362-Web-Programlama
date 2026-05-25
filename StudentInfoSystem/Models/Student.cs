namespace StudentInfoSystem.Models{

    public class Student
    {
        public int Id{get;set;}
        public string StudentNumber{get;set;}
        public string FullName{get;set;}
        public string Department{get;set;}
        public string Email{get;set;}
        
        // Navigation Property
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}

