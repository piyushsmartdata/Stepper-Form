namespace StepperFormApplication.Entities
{
    public class ApplicationDraft
    {
        public Guid Id { get; set; } = Guid.NewGuid(); 
        public string UserId { get; set; } = string.Empty;

        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }

        public string AddressLine { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        public string DocumentPath { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
