using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace EventregSystem.Models
{
    public class Participant
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        [ValidateNever]
        public List<Registration> Registrations { get; set; }
    }
}