using System.ComponentModel.DataAnnotations;

namespace StepperFormApplication.Entities
{
    public class SubmitFormRequest
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
    }
}
