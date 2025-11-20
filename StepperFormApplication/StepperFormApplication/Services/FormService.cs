using Microsoft.EntityFrameworkCore;
using StepperFormApplication.Context;
using StepperFormApplication.Entities;

namespace StepperFormApplication.Services
{

    public class FormService : IFormService
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public FormService(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<ApplicationDraft> GetDraftAsync(string userId)
        {
            return await _db.Drafts.FirstOrDefaultAsync(d => d.UserId == userId);
        }

        public async Task SaveDraftAsync(ApplicationDraft draft)
        {
            draft.LastUpdated = DateTime.UtcNow;
            _db.Drafts.Add(draft);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateDraftAsync(ApplicationDraft draft)
        {
            var existing = await GetDraftAsync(draft.UserId);
            if (existing == null) return;

            existing.FullName = draft.FullName;
            existing.DateOfBirth = draft.DateOfBirth;
            existing.Email = draft.Email;
            existing.MobileNumber = draft.MobileNumber;
            existing.AddressLine = draft.AddressLine;
            existing.City = draft.City;
            existing.State = draft.State;
            existing.ZipCode = draft.ZipCode;
            existing.DocumentPath = draft.DocumentPath;
            existing.LastUpdated = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }

        public async Task<string> UploadDocumentAsync(string userId, IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.ContentRootPath, "Uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            var draft = await GetDraftAsync(userId);
            if (draft != null)
            {
                draft.DocumentPath = fileName;
                draft.LastUpdated = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }

            return fileName;
        }

        public async Task<Guid> SubmitFormAsync(string userId)
        {
            var submission = new FinalSubmission
            {
                UserId = userId,
                SubmittedAt = DateTime.UtcNow
            };

            _db.Submissions.Add(submission);
            await _db.SaveChangesAsync();

            return submission.Id;
        }
    }

}