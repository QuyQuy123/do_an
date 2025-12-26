using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UniversityManagement.Data.Models;
using UniversityManagement.Data.UOW;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace UniversityManagement.CMSControllers
{
    [Microsoft.AspNetCore.Mvc.Route("Admin/[controller]")]
    public class AttachmentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly ILogger<AttachmentController> _log;
        private readonly IWebHostEnvironment _env;
        public AttachmentController(IWebHostEnvironment env, ILogger<AttachmentController> log, IConfiguration config, IUnitOfWork unitOfWork)
        {
            _env = env;
            _log = log;
            _config = config;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(100_000_000)] // 100MB as example
        [Authorize] // require auth
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("File missing");

            // Validate file type/size here
            var allowed = new[] { ".png", ".jpg", ".jpeg", ".pdf", ".docx", ".zip" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext)) return BadRequest("File type not allowed");

            var uploadsRoot = Path.Combine(_env.ContentRootPath, "Uploads");
            if (!Directory.Exists(uploadsRoot)) Directory.CreateDirectory(uploadsRoot);

            var fileId = Guid.NewGuid();
            var fileNameOnDisk = fileId + ext;
            var path = Path.Combine(uploadsRoot, fileNameOnDisk);

            using (var stream = System.IO.File.Create(path))
            {
                await file.CopyToAsync(stream);
            }

            var att = new Attachment
            {
                Id = fileId,
                FileName = file.FileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                StoragePath = path,
                UploadedBy = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "anonymous"
            };
            await _unitOfWork.AttachmentRepository.Add(att);

            return Ok(new { attachmentId = att.Id, fileName = att.FileName });
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> Download(Guid id)
        {
            var att = await _unitOfWork.AttachmentRepository.Get(x => x.Id == id);
            if (att == null) return NotFound();

            var fs = System.IO.File.OpenRead(att.StoragePath);
            return File(fs, att.ContentType, att.FileName);
        }
    }
}
