using StepperFormApplication.Entities;

namespace StepperFormApplication.Services
{
    public interface IFormService
    {
        Task<ApplicationDraft> GetDraftAsync(string userId);
        Task SaveDraftAsync(ApplicationDraft draft);
        Task UpdateDraftAsync(ApplicationDraft draft);
        Task<string> UploadDocumentAsync(string userId, IFormFile file);
        Task<Guid> SubmitFormAsync(string userId);
    }
}
