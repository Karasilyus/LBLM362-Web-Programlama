using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventregSystem.Models
{
    public class Registration
    {
        public int Id { get; set; }

        public int EventId { get; set; }
        [ForeignKey("EventId")]      
        [ValidateNever]
        public Event Event { get; set; }

        public int ParticipantId { get; set; }
        [ForeignKey("ParticipantId")] 
        [ValidateNever]
        public Participant Participant { get; set; }

        public DateTime RegistrationDate { get; set; }
    }
}