using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace EventregSystem.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string EventName { get; set; }
        public string Location { get; set; }
        public DateTime EventDate { get; set; }
        public int Capacity { get; set; }
        
        [ValidateNever]
        public List<Registration> Registrations { get; set; }
    }
}