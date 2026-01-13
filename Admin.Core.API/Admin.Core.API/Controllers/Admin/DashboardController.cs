using Admin.Core.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;

        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        [Route("pendingReqApprovalList")]
        public async Task<IActionResult> GetPendingReqApprovalList(int approvalOfficerId, string financialYear)
        {
            return Ok(await _dashboardService.GetPendingApprovalList(approvalOfficerId, financialYear));
        }

        [HttpGet]
        [Route("pendingDispatchList")]
        public async Task<IActionResult> GetPendingDispatchList(int adminId, string financialYear)
        {
            return Ok(await _dashboardService.GetPendingDispatchList(adminId, financialYear));
        }
    }
}
