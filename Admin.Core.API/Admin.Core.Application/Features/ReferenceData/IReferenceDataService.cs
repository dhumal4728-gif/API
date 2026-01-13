using Admin.Core.Application.Common.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.ReferenceData
{
    public interface IReferenceDataService
    {
        List<ReferenceDataResult> GetVendorList();
        List<dynamic> GetCategoriesList();
        List<dynamic> GetSubCategoryList(int categoryId);
        List<dynamic> GetItemList(int categoryId, int subCategoryId,string searchText);
        List<ReferenceDataResult> GetStateList();
        List<dynamic> GetDistrictList(int stateId);
        List<dynamic> GetAllLedgersList(bool includeInActive, string searchText);
        List<dynamic> GetCityList(int stateId, int districtId);
        List<ReferenceDataResult> GetBranchList(int stateId, int districtId);
        List<ReferenceDataResult> GetSecurityQuestion();
        List<ReferenceDataResult> GetAreaList();
        List<ReferenceDataResult> StatusList(string appType);
        dynamic GetBranchOpeningStock(int branchId, int itemId);
        dynamic GetDispatchAssetCode(int dispatchRequestId);
        List<ReferenceDataResult> FinancialYearList();
        List<ReferenceDataResult> RoleList(string appType);
        List<dynamic> DesignationList(int locationId);
        List<dynamic> DesignationRoleList(int designationId, int locationId);
        List<dynamic> DepartmentList();
        List<ReferenceDataResult> VoucherTypes();
        List<dynamic> ChargeHeadList(int branchId);
        List<dynamic> CostCategories();
        List<dynamic> CostCenterList();
        List<dynamic> WorkingCityList();
        List<dynamic> PositionHistoryList();
        List<dynamic> CostCategoriesByLedger(int ledgerId);
        List<ReferenceDataResult> RoomTypeList();
        List<ReferenceDataResult> StructuresList();
        List<ReferenceDataResult> FlooringList();
        List<ReferenceDataResult> ElectricityDetailsList();
        List<ReferenceDataResult> BillerDetailsList();
        List<ReferenceDataResult> GetUACItemList();
        List<dynamic> GetUserAssignBranchList(int loginId);
        List<dynamic> GetDesignationItemById(int Id);
        List<dynamic> GetLocationList();
        List<dynamic> GetRegionList();
        List<dynamic> GetVendorTypeList();
        List<dynamic> GetBranchListBySearchTerm();
        List<dynamic> GetEmployeeListBySearchTerm();
        List<dynamic> GetLinkLedgerList();
        List<dynamic> GetLCLLedgerList();
        List<dynamic> GetCarrierLedgerList();
        List<dynamic> GetAreaListById(int districtId);
        List<dynamic> GetDesignationItemList(int categoryId, int subCategoryId, int designationRoleId, int branchId);
        List<dynamic> GetEmployeeSizingItems();
        dynamic CheckIfEmployeeSizingInfoExists(int contactId, string financialYear);
        string SaveEmployeeSizingInfo(EmployeeSizingInfo sizingInfo);


    }
}
