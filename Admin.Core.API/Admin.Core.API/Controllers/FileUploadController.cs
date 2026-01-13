using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Import;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Admin.Core.Application.Models.Common;
using Microsoft.AspNetCore.StaticFiles;

namespace Admin.Core.API.Controllers
{
    [Route("api/upload")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {
        private readonly IDataImportService _dataImportService;
        private readonly string _hrFileUploadPath;
        private readonly string _adminFileUploadPath;
        private readonly string _otherUploadPath;

        public FileUploadController(IDataImportService dataImportService, IConfiguration configuration)
        {
            _dataImportService = dataImportService;
            _adminFileUploadPath = configuration["ApplicationVariables:UploadFolderPath"];
            _hrFileUploadPath = configuration["ApplicationVariables:HRExcelUploadFolderPath"];
            _otherUploadPath = configuration["ApplicationVariables:OtherFileUploadPath"];
        }

        [HttpPost]
        [Route("consumption")]
        public async Task<IActionResult> ImportConsumptionData(IFormFile file)
        {
            if (await ReadAndUploadFileToDirectory(file, _adminFileUploadPath))
            {
                CommandResult result = await _dataImportService.ImportConsumptionData(file.FileName);
                if (!result.IsSuccess)
                {
                    return BadRequest(result.FailureReason);
                }
                return Ok(new { uploadSuccess = result.IsSuccess });
            }
            return BadRequest("File upload failed. Unable to upload file");
        }

        [HttpPost]
        [Route("branchGcUpload")]
        public async Task<IActionResult> ImportBranchGcData(IFormFile file)
        {
            if (await ReadAndUploadFileToDirectory(file, _hrFileUploadPath))
            {
                CommandResult result = await _dataImportService.ImportBranchGcData(file.FileName);
                if (!result.IsSuccess)
                {
                    return BadRequest(result.FailureReason);
                }
                return Ok(new { uploadSuccess = result.IsSuccess });
            }
            return BadRequest("File upload failed. Unable to upload file");
        }

        [HttpPost]
        [Route("fileUpload")]
        public async Task<IActionResult> UploadFile([FromForm] UploadModel model)
        {
            try
            {
                await Task.Run(() =>
                {
                    // Use Path.Combine to correctly build the directory path across platforms
                    Parallel.ForEach(model.Files, async (item) =>
                    {
                        // Generate the directory path using model.ModuleName and model.EntityId
                        var directoryPath = Path.Combine(_otherUploadPath, model.ModuleName, model.EntityId.ToString());

                        // Ensure the directory exists
                        if (!Directory.Exists(directoryPath))
                            Directory.CreateDirectory(directoryPath);

                        // Call the method to upload the file to the generated path
                        await ReadAndUploadFileToDirectory(item, directoryPath);
                    });
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }
        //public async Task<IActionResult> UploadFile([FromForm] UploadModel model)
        //{
        //    try
        //    {
        //        await Task.Run(() =>
        //        {
        //            Parallel.ForEach(model.Files, async (item) =>
        //            {
        //                await ReadAndUploadFileToDirectory(item, $"{_otherUploadPath}{model.EntityId}/");
        //            });
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //    return Ok();
        //}




        [HttpPost]
        [Route("download")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadFile(DownloadModel model)
        {
            byte[] result = null;
            string contentType = "application/octet-stream"; // Default content type

            try
            {
                // Combine file path using Path.Combine to avoid issues with path separators
                string filePath = Path.Combine(_otherUploadPath,model.ModuleName,model.EntityId.ToString(), model.FileName);

                // Ensure the file exists
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found.");
                }

                // Read the file bytes asynchronously
                result = await System.IO.File.ReadAllBytesAsync(filePath);

                // Try to get the content type based on the file extension
                if (!new FileExtensionContentTypeProvider().TryGetContentType(model.FileName, out contentType))
                {
                    contentType = "application/octet-stream"; // Fallback content type
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

            // Return the file with proper content type and filename
            return File(result, contentType, model.FileName);
        }

        //public async Task<IActionResult> DownloadFile(DownloadModel model)
        //{
        //    byte[] result = null;
        //    string contentType;
        //    try
        //    {
        //        result = await System.IO.File.ReadAllBytesAsync($"{_otherUploadPath}{model.EntityId}/{model.FileName}");
        //        if(!new FileExtensionContentTypeProvider().TryGetContentType(model.FileName, out contentType))
        //        {
        //            contentType = "application/octet-stream";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //    return File(result, contentType, model.FileName);
        //}


        //private async Task<bool> ReadAndUploadFileToDirectory(IFormFile file, string filePath)
        //{
        //    try
        //    {
        //        using (var stream = new MemoryStream())
        //        {
        //            await file.CopyToAsync(stream);
        //            if (!Directory.Exists(filePath))
        //                Directory.CreateDirectory(filePath);

        //            await System.IO.File.WriteAllBytesAsync($"{filePath}{file.FileName}", stream.ToArray());
        //            stream.Close();
        //            stream.Dispose();
        //            return true;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        private async Task<bool> ReadAndUploadFileToDirectory(IFormFile file, string filePath)
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    // Copy the uploaded file to the memory stream
                    await file.CopyToAsync(stream);

                    // Ensure the directory exists
                    if (!Directory.Exists(filePath))
                        Directory.CreateDirectory(filePath);

                    // Write the file to disk
                    await System.IO.File.WriteAllBytesAsync($"{filePath}/{file.FileName}", stream.ToArray());

                    // Clean up the stream
                    stream.Close();
                    stream.Dispose();

                    return true;
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (optional)
                throw new Exception("Error uploading file", ex);
            }
        }

    }
}
