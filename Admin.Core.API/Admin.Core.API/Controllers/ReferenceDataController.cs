using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.ReferenceData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace Admin.Core.API.Controllers
{
    [Route("api/referenceData")]
    [ApiController]
    public class ReferenceDataController : ControllerBase
    {
        private readonly IReferenceDataService _referenceDataService;

        public ReferenceDataController(IReferenceDataService referenceDataService)
        {
            _referenceDataService = referenceDataService;
        }

        [HttpGet]
        [Route("vendors")]
        public IActionResult GetVendors()
        {
            var vendorList = _referenceDataService.GetVendorList();
            return Ok(vendorList);
        }

        [HttpGet]
        [Route("categories")]
        public IActionResult GetCategories()
        {
            var categories = _referenceDataService.GetCategoriesList();
            return Ok(categories);
        }

        [HttpGet]
        [Route("subCategory")]
        public IActionResult GetSubcategory(int categoryId)
        {
            var subcategories = _referenceDataService.GetSubCategoryList(categoryId);
            return Ok(subcategories);
        }

        [HttpGet]
        [Route("items")]
        public IActionResult GetItems(int categoryId, int subCategoryId, string searchText)
        {
            var itemsList = _referenceDataService.GetItemList(categoryId, subCategoryId, searchText);
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("states")]
        public IActionResult GetStates()
        {
            var itemsList = _referenceDataService.GetStateList();
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("districts")]
        public IActionResult GetDistrict(int stateId)
        {
            var itemsList = _referenceDataService.GetDistrictList(stateId);
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("cities")]
        public IActionResult GetCities(int stateId, int districtId)
        {
            var itemsList = _referenceDataService.GetCityList(stateId, districtId);
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("branchList")]
        public IActionResult GetBranchList(int stateId, int districtId)
        {
            var itemsList = _referenceDataService.GetBranchList(stateId, districtId);
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("questions")]
        public IActionResult GetSecurityQuestion()
        {
            var itemsList = _referenceDataService.GetSecurityQuestion();
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("arealist")]
        public IActionResult GetArea()
        {
            var itemsList = _referenceDataService.GetAreaList();
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("statuslist")]
        public IActionResult GetStatusList(string appType)
        {
            var itemsList = _referenceDataService.StatusList(appType);
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("branchStock")]
        public IActionResult GetBranchOpeningStock(int branchId, int itemId)
        {
            var branchStockDetails = _referenceDataService.GetBranchOpeningStock(branchId, itemId);
            return Ok(branchStockDetails);
        }

        [HttpGet]
        [Route("assetCode")]
        public IActionResult GetDispatchAssetCode(int dispatchRequestId)
        {
            var assetCodes = _referenceDataService.GetDispatchAssetCode(dispatchRequestId);
            return Ok(assetCodes);
        }

        [HttpGet]
        [Route("financialYear")]
        public IActionResult GetFinancialYear()
        {
            var yearList = _referenceDataService.FinancialYearList();
            return Ok(yearList);
        }

        [HttpGet]
        [Route("roles")]
        public IActionResult GetRoles(string appType)
        {
            var roleList = _referenceDataService.RoleList(appType);
            return Ok(roleList);
        }

        [HttpGet]
        [Route("designations")]

        public IActionResult GetDesignationList(int locationId)
        {
            var designationList = _referenceDataService.DesignationList(locationId);
            return Ok(designationList);
        }

        [HttpGet]
        [Route("designationRole")]

        public IActionResult GetDesignationRolesList(int designationId, int locationId)
        {
            var designationRoleId = _referenceDataService.DesignationRoleList(designationId, locationId);
            return Ok(designationRoleId);
        }


        [HttpGet]
        [Route("departments")]

        public IActionResult GetDepartments()
        {
            var designationRoleId = _referenceDataService.DepartmentList();
            return Ok(designationRoleId);
        }

        [HttpGet]
        [Route("voucherType")]
        public IActionResult GetVoucherType()
        {
            var voucherTypeList = _referenceDataService.VoucherTypes();
            return Ok(voucherTypeList);
        }

        [HttpGet]
        [Route("chargeHead")]
        public IActionResult ChargeHeadList(int branchId)
        {
            var voucherTypeList = _referenceDataService.ChargeHeadList(branchId);
            return Ok(voucherTypeList);
        }

        [HttpGet]
        [Route("costCategories")]
        public IActionResult GetCostCategories()
        {
            var costCategoryList = _referenceDataService.CostCategories();
            return Ok(costCategoryList);
        }

        [HttpGet]
        [Route("costCenter")]

        public IActionResult CostCenterList()
        {
            var costCenter = _referenceDataService.CostCenterList();
            return Ok(costCenter);
        }

        [HttpGet]
        [Route("workingCityList")]

        public IActionResult WorkingCityList()
        {
            var costCenter = _referenceDataService.WorkingCityList();
            return Ok(costCenter);
        }

        [HttpGet]
        [Route("positionHistoryList")]

        public IActionResult PositionHistoryList()
        {
            var costCenter = _referenceDataService.PositionHistoryList();
            return Ok(costCenter);
        }

        [HttpGet]
        [Route("getCostCategoriesByLedger")]
        public IActionResult CostCategoriesByLedger(int ledgerId)
        {
            var costCenter = _referenceDataService.CostCategoriesByLedger(ledgerId);
            return Ok(costCenter);
        }

        [HttpGet]
        [Route("getRoomTypes")]
        public IActionResult GetRoomTypes()
        {
            var roomTypes = _referenceDataService.RoomTypeList();
            return Ok(roomTypes);
        }

        [HttpGet]
        [Route("getStructuresList")]
        public IActionResult GetStructuresList()
        {
            var structues = _referenceDataService.StructuresList();
            return Ok(structues);
        }

        [HttpGet]
        [Route("getFlooringList")]
        public IActionResult GetFlooringList()
        {
            var flooringTypes = _referenceDataService.FlooringList();
            return Ok(flooringTypes);
        }

        [HttpGet]
        [Route("getElectricityDetailsList")]
        public IActionResult GetElectricityDetailsList()
        {
            var electricityDetails = _referenceDataService.ElectricityDetailsList();
            return Ok(electricityDetails);
        }

        [HttpGet]
        [Route("getBillerDetailsList")]
        public IActionResult GetBillerDetailsList()
        {
            var billerDetails = _referenceDataService.BillerDetailsList();
            return Ok(billerDetails);
        }

        [HttpGet]
        [Route("getUACItemList")]
        public IActionResult GetUACItemList()
        {
            var uacItemList = _referenceDataService.GetUACItemList();
            return Ok(uacItemList);
        }


        [HttpGet]
        [Route("getUserAssignBranchList")]
        public IActionResult GetBranchAccessByUser(int userId)
        {
            var result = _referenceDataService.GetUserAssignBranchList(userId);

            return Ok(result);
        }

        [HttpGet]
        [Route("getDesignationItemById")]
        public IActionResult GetDesignationItemById(int Id)
        {
            var result = _referenceDataService.GetDesignationItemById(Id);

            return Ok(result);
        }

        [HttpGet]
        [Route("locationList")]
        public IActionResult GetLocationList()
        {
            var locationList = _referenceDataService.GetLocationList();
            return Ok(locationList);
        }
        [HttpGet]
        [Route("regionList")]
        public IActionResult GetRegionList()
        {
            var locationList = _referenceDataService.GetRegionList();
            return Ok(locationList);
        }


        [HttpGet]
        [Route("getLedgersList")]
        public IActionResult GetAllLedgersList(bool includeInActive, string searchText)
        {
            var itemsList = _referenceDataService.GetAllLedgersList(includeInActive, searchText);
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("getVendorTypeList")]
        public IActionResult GetVendorTypeList()
        {
            var itemsList = _referenceDataService.GetVendorTypeList();
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("getBranchListBySearchTerm")]
        public IActionResult GetBranchListBySearchTerm()
        {
            var itemsList = _referenceDataService.GetBranchListBySearchTerm();
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("getEmployeeListBySearchTerm")]
        public IActionResult GetEmployeeListBySearchTerm()
        {
            var itemsList = _referenceDataService.GetEmployeeListBySearchTerm();
            return Ok(itemsList);
        }

        [HttpGet]
        [Route("getLinkLedgerList")]
        public IActionResult GetLinkLedgerList()
        {
            var uacItemList = _referenceDataService.GetLinkLedgerList();
            return Ok(uacItemList);
        }

        [HttpGet]
        [Route("getLCLLedgerList")]
        public IActionResult GetLCLLedgerList()
        {
            var uacItemList = _referenceDataService.GetLCLLedgerList();
            return Ok(uacItemList);
        }

        [HttpGet]
        [Route("GetCarrierLedgerList")]
        public IActionResult GetCarrierLedgerList()
        {
            var uacItemList = _referenceDataService.GetCarrierLedgerList();
            return Ok(uacItemList);
        }

        [HttpGet]
        [Route("GetAreaListById")]
        public IActionResult GetAreaListById(int districtId)
        {
            var result = _referenceDataService.GetAreaListById(districtId);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetDesignationWiseItems")]
        public IActionResult GetDesignationItemList(int categoryId, int subCategoryId, int designationRoleId, int branchId)
        {
            var result = _referenceDataService.GetDesignationItemList(categoryId, subCategoryId, designationRoleId, branchId);

            return Ok(result);
        }

        [HttpGet]
        [Route("getEmployeeSizingItems")]
        public IActionResult GetEmployeeSizingItems()
        {
            var result = _referenceDataService.GetEmployeeSizingItems();
            return Ok(result);
        }

        [HttpGet]
        [Route("checkIfSizingInfoExists")]
        public IActionResult CheckIfEmployeeSizingInfoExists(int contactId, string financialYear)
        {
            var result = _referenceDataService.CheckIfEmployeeSizingInfoExists(contactId, financialYear);
            return Ok(result);
        }

        [HttpPost]
        [Route("saveSizingInfo")]
        public IActionResult SaveSizingInfo(EmployeeSizingInfo sizingInfo)
        {
            var result = _referenceDataService.SaveEmployeeSizingInfo(sizingInfo);
            return Ok(new { Message = result });
        }


    }
}
