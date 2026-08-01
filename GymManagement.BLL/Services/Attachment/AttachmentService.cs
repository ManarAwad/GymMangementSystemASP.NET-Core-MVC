using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace GymManagement.BLL.Services.Attachment
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long _maxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly ILogger<AttachmentService> logger;
        private readonly IWebHostEnvironment env; // i need it to get content root path
        private readonly string[] allowedExtensions = {".png", ".jpeg", ".jpg" };
        public AttachmentService(ILogger<AttachmentService> logger, IWebHostEnvironment env)
        {
            this.logger = logger;
            this.env = env;
        }

        public bool Delete(string fileName, string folderName)
        {
            var fullPath = Path.Combine(env.ContentRootPath, folderName, fileName);
            try
            {
                if(!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed To Delete Attachment {fileName}");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if(string.IsNullOrEmpty(fileName) || string.IsNullOrWhiteSpace(folderName)) return null;

            var fullPath = Path.Combine(env.ContentRootPath, folderName, fileName);
            if (!File.Exists(fullPath)) return null;

            // not use using keyword bcuz by defult close when make return to action
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read); 
            var extension = Path.GetExtension(fullPath).ToLower();
            var contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream" // it is common to use unknown content type
            };
            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream == null || !fileStream.CanRead) return null; // check if i can read it or not
            if (fileName.Length == 0) return null;

            if (fileStream.Length > _maxFileSize)
            {
                logger.LogError($"File Rejected : File Too Large {fileStream.Length} Bytes");
                return null;
            }

            var extention = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extention) || !allowedExtensions.Contains(extention))
            {
                logger.LogError($"File Rejected : Extension {extention} Not Allowed");
                return null;
            };

            var uploadsFolder = Path.Combine(env.ContentRootPath, folderName);
            Directory.CreateDirectory(uploadsFolder); // if folder not exist create it

            var storedFileName = $"{Guid.NewGuid()}{fileName}";

            var filePath = Path.Combine(uploadsFolder, storedFileName); // full path of pic

            try
            {
                using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex) 
            {
                logger.LogError(ex, $"Failed To Upload File {fileName}");
                return null;
            }
        }
    }
}
