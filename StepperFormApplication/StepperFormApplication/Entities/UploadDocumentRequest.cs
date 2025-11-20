namespace StepperFormApplication.Entities
{
    public class UploadDocumentRequest
    {
        public string UserId { get; set; }
        public IFormFile File { get; set; }
    }
}
