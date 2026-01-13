using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Import;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/import")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IDataImportService _dataImportService;

        public UploadController() { }

        public UploadController(IDataImportService dataImportService)
        {
            _dataImportService = dataImportService;
        }

        [HttpPost]
        [Route("consumption")]
        public async Task<IActionResult> ImportConsumptionData(string fileName)
        {
            CommandResult result = await _dataImportService.ImportConsumptionData(fileName);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(new { uploadSuccess = result.IsSuccess });
        }

        [HttpPost]
        [Route("branchGcUpload")]
        public async Task<IActionResult> ImportBranchGcData(string fileName)
        {
            CommandResult result = await _dataImportService.ImportBranchGcData(fileName);
            if (!result.IsSuccess)
            {
                return BadRequest(result.FailureReason);
            }
            return Ok(new { uploadSuccess = result.IsSuccess });
        }
    }
}