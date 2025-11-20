using Microsoft.AspNetCore.Mvc;
using StepperFormApplication.Entities;
using StepperFormApplication.Services;

namespace StepperFormApplication.Controllers
{

    [ApiController]
    [Route("api/form")]
    public class FormController : ControllerBase
    {
        private readonly IFormService _formService;

        public FormController(IFormService formService)
        {
            _formService = formService;
        }

      
        [HttpPost("savedraft")]
        public async Task<IActionResult> SaveDraft([FromBody] ApplicationDraft draft)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _formService.SaveDraftAsync(draft);
            return Ok(new { message = "Draft saved", draft.Id });
        }

        [HttpPut("savedraft")]
        public async Task<IActionResult> UpdateDraft([FromBody] ApplicationDraft draft)
        {
            var existing = await _formService.GetDraftAsync(draft.UserId);
            if (existing == null)
                return NotFound(new { message = "Draft not found" });

            await _formService.UpdateDraftAsync(draft);
            return Ok(new { message = "Draft updated" });
        }

        [HttpGet("getdraft")]
        public async Task<IActionResult> GetDraft([FromQuery] string userId)
        {
            var draft = await _formService.GetDraftAsync(userId);
            if (draft == null)
                return NotFound(new { message = "No draft found for this user" });

            return Ok(draft);
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentRequest request)
        {
            if (string.IsNullOrEmpty(request.UserId))
                return BadRequest(new { message = "User ID is required" });

            if (request.File == null || request.File.Length == 0)
                return BadRequest(new { message = "No file uploaded" });

            var fileName = await _formService.UploadDocumentAsync(request.UserId, request.File);
            return Ok(new { message = "File uploaded", fileName });
        }


        [HttpPost("submit")]
        public async Task<IActionResult> SubmitForm([FromBody] string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest(new { message = "User ID is required" });

            var draft = await _formService.GetDraftAsync(userId);
            if (draft == null)
                return NotFound(new { message = "No draft found to submit" });

            var applicationNumber = await _formService.SubmitFormAsync(userId);
            return Ok(new { message = "Form submitted", applicationNumber });
        }
    }
}
