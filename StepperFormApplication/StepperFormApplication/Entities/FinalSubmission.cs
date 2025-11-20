namespace StepperFormApplication.Entities
{
    public class FinalSubmission
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ApplicationNumber { get; set; } = Guid.NewGuid();
        public string UserId { get; set; }
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
