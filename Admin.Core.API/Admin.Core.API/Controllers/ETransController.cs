using Admin.Core.Application.Features.ETrans;
using Admin.Core.Application.Features.ReferenceData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Admin.Core.API.Controllers
{
    [Route("api/etrans")]
    [ApiController]
    public class ETransController : ControllerBase
    {
        private readonly IETransDataService _eTransDataService;
 
        public ETransController(IETransDataService eTransDataService)
        {

            _eTransDataService = eTransDataService;
        }

        [HttpGet]
        [Route("LedgerList")]
        public async Task<IActionResult> GetLedgerList()
        {
            var Ledger = _eTransDataService.GetLedgerList();
            return Ok(Ledger);
        }

        [HttpGet]
        [Route("getEtransLedgersList")]
        public IActionResult GetEtransLedgersList(bool includeInActive, string searchText)
        {
            var itemsList = _eTransDataService.GetEtransLedgersList(includeInActive, searchText);
            return Ok(itemsList);
        }


        [HttpGet]
        [Route("LedgerListForVendor")]
        public async Task<IActionResult> GetLedgerListForVendor()
        {
            var Ledger = _eTransDataService.GetLedgerListForVendor();
            return Ok(Ledger);
        }
        [HttpGet]
        [Route("LedgerListForBranch")]
        public async Task<IActionResult> GetLedgerListForBranch()
        {
            var Ledger = _eTransDataService.GetLedgerListForBranch();
            return Ok(Ledger);
        }

        //[HttpGet]
        //[Route("GetLedgerById")]
        //public async Task<IActionResult> GetLedgerById(int ledgerId)
        //{
        //    var result = _eTransDataService.GetLedgerById(ledgerId);
        //    return Ok(result);
        //}

        //[HttpGet]
        //[Route("GetCostCategoriesByLedgerId")]
        //public async Task<IActionResult> GetCostCategoriesByLedgerId( int ledgerId)
        //{
        //    var result = _eTransDataService.GetCostCategoriesByLedgerId(ledgerId);
        //    return Ok(result);
        //}
    }
}
