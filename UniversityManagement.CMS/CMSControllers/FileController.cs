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
    public class FileController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly ILogger<FileController> _log;
        private readonly IWebHostEnvironment _env;
        public FileController(IWebHostEnvironment env, ILogger<FileController> log, IConfiguration config, IUnitOfWork unitOfWork)
        {
            _env = env;
            _log = log;
            _config = config;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File không hợp lệ");

            // Tạo tên file duy nhất
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            // Đường dẫn lưu file trong wwwroot/images
            var folderPath = Path.Combine("wwwroot", "images");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var filePath = Path.Combine(folderPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Trả ra URL cho client
            var fileUrl = $"{Request.Scheme}://{Request.Host}/images/{fileName}";

            return Ok(new
            {
                fileName = fileName,
                url = fileUrl
            });
        }
    }
}
