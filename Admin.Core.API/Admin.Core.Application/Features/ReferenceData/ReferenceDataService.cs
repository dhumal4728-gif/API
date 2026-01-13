using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.Requisition.Commands;
using Admin.Core.Application.Models.Admin.Requisition;
using Admin.Core.Application.Models.NewBranch;
using Admin.Core.Domain.Model.Admin.RequisitionRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using Dapper;
using MediatR;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.ReferenceData
{
    public class ReferenceDataService : IReferenceDataService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;


        public ReferenceDataService(IDbConnectionString dbConnectionString, IMediator mediator, IMapper mapper)
        {
            _dbConnectionString = dbConnectionString;
            _mediator = mediator;
            _mapper = mapper;
        }

        public List<dynamic> GetCategoriesList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "categorylist" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetItemList(int categoryId, int subCategoryId, string searchText)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "itemlist", categoryId, subCategoryId, searchText }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetSubCategoryList(int categoryId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "subcategorylist", categoryId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> GetVendorList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "vendorlist" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> GetStateList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "statelist" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetCityList(int stateId, int districtId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "citylist", stateId, districtId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetDistrictList(int stateId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "districtlist", stateId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> GetBranchList(int stateId, int districtId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "branchlist", stateId, districtId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> GetSecurityQuestion()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "questions" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> GetAreaList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "arealist" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> StatusList(string appType)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "statusList", appType }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public dynamic GetBranchOpeningStock(int branchId, int itemId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "branchStock", branchId, itemId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public dynamic GetDispatchAssetCode(int dispatchRequestId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "dispatchAssetCode", dispatchRequestId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> FinancialYearList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceFinancialYear, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> RoleList(string appType)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "roleList", appType }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> DesignationList(int locationId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "designationList", locationId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> DesignationRoleList(int designationId, int locationId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "designationRoles", designationId, locationId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> DepartmentList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "departmentList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> VoucherTypes()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "voucherTypes" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> ChargeHeadList(int branchId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "chargeHeadName", branchId = branchId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> CostCategories()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "costCategories" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> CostCenterList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "costCenter" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> WorkingCityList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "workingBranchList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> PositionHistoryList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Contact.SP_HR_JoiningFormalitiesMaster, new { mode = "positionHistoryList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> CostCategoriesByLedger(int ledgerId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "getCostCategoriesByLedger", ledgerId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> RoomTypeList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "getRoomType" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> StructuresList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "getStructuresList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> FlooringList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "getFlooringList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> ElectricityDetailsList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "getElectricityList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> BillerDetailsList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "getBillersList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<ReferenceDataResult> GetUACItemList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<ReferenceDataResult>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "UACItemList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetUserAssignBranchList(int loginId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {


                return conn.Query<dynamic>(SqlConstants.Common.SP_GetUserAssignBranchList, new { LogintId = loginId, mode = "branchAccessByUser" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetDesignationItemById(int Id)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {

                return conn.Query<dynamic>(SqlConstants.Item.SP_DesignationRoleMappingMaster,
                new
                {
                    Id = Id,
                    mode = "Select"
                },
                commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetLocationList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "locationlist" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }
        public List<dynamic> GetRegionList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "GetRegionList" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetAllLedgersList(bool includeInActive, string searchText)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Legder.SP_LedgerNameList, new
                {
                    //mode = "locationlist" ,
                    incInActive = includeInActive,
                    searchText = searchText,

                }, commandType: CommandType.StoredProcedure).ToList();
            }
        }
        public List<dynamic> GetVendorTypeList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Vendor.SP_GetVendorTypeForAdmin, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetBranchListBySearchTerm()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                var parameters = new { mode = "BranchListBySearch" };
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues,
                    parameters,
                    commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetEmployeeListBySearchTerm()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                var parameters = new { mode = "EmployeeListBySearch" };
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues,
                    parameters,
                    commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetLinkLedgerList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Legder.SP_LedgerMaster, new { mode = "AllLinkLedger" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetLCLLedgerList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Legder.SP_LedgerMaster, new { mode = "AllLCLLedger" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetCarrierLedgerList()
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Legder.SP_LedgerMaster, new { mode = "AllCarrierLedger" }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetAreaListById(int districtId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {

                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues,
                new
                {
                    districtId = districtId,
                    mode = "arealistforBranchMaster"
                },
                commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetDesignationItemList(int categoryId, int subCategoryId, int designationRoleId, int branchId)
        {
            using (var conn = _dbConnectionString.GetConnection())
            {
                return conn.Query<dynamic>(SqlConstants.Common.SP_GetReferenceDataValues, new { mode = "designationWiseitemlist", categoryId, subCategoryId, designationRoleId, branchId }, commandType: CommandType.StoredProcedure).ToList();
            }
        }

        public List<dynamic> GetEmployeeSizingItems()
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                return connection.Query<dynamic>(SqlConstants.UserApproval.SP_EmployeeSizingInfo, new { mode = "getEmployeeSizingItems" }, commandType: CommandType.StoredProcedure).ToList();

            }
        }

        public dynamic CheckIfEmployeeSizingInfoExists(int contactId, string financialYear)
        {

            using (var connection = _dbConnectionString.GetConnection())
            {
                var param = new DynamicParameters();
                param.Add("ContactId", contactId);
                param.Add("FinancialYear", financialYear);
                param.Add("mode", "checkIfExists");
                return connection.Query<bool>(SqlConstants.UserApproval.SP_EmployeeSizingInfo, param, commandType: CommandType.StoredProcedure);

            }

        }

        public string SaveEmployeeSizingInfo(EmployeeSizingInfo sizingInfo)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("ContactId", sizingInfo.ContactId);
                    param.Add("ItemId", sizingInfo.ItemId);
                    param.Add("SizingInfo", sizingInfo.SizingInfo);
                    param.Add("FinancialYear", sizingInfo.FinancialYear);
                    param.Add("mode", nameof(SqlMode.Insert));
                    var sizingInfoResult = connection.ExecuteAsync(SqlConstants.UserApproval.SP_EmployeeSizingInfo, param, commandType: CommandType.StoredProcedure);

                    //      var requisitionModel = _mapper.Map<CreateRequisitionModel>(sizingInfo);
                    var requisitionModel = new CreateRequisitionModel();

                    requisitionModel.RequisitionDate = DateTime.Now.ToString("dd/MM/yyyy");
                    requisitionModel.RequisitionName = sizingInfo.RequisitionName;
                    requisitionModel.FinancialYear = sizingInfo.FinancialYear;
                    requisitionModel.RequisitionDesignation = sizingInfo.RequisitionDesignation;
                    requisitionModel.BranchId = sizingInfo.BranchId;
                    requisitionModel.PurchaseType = sizingInfo.PurchaseType;
                    requisitionModel.BranchType = sizingInfo.BranchType;
                    requisitionModel.RequestType = 1;
                    requisitionModel.CreatedBy = sizingInfo.CreatedBy;


                    requisitionModel.RequisitionItems = new List<CreateRequisitionItemModel>()
                    {
                        new CreateRequisitionItemModel()
                        {
                            CategoryId = sizingInfo.CategoryId,
                            SubCategoryId = sizingInfo.SubCategoryId,
                            Quantity = 2,
                            ItemId = sizingInfo.ItemId,
                            PerUnitPrice = sizingInfo.PerUnitPrice,
                            UserId = sizingInfo.ContactId,
                            RequestType = sizingInfo.RequestType,
                            Reason = "Auto requisition raised for Diwali"
                        }
                    };

                    var commandResult = _mediator.Send(new CreateRequisitionCommand { Model = requisitionModel }).Result;
                    var tuple = (Tuple<int, string>)commandResult.Output;

                    connection.ExecuteAsync(SqlConstants.UserApproval.SP_EmployeeSizingInfo, new
                    {
                        mode = "updateRequisitionNo",
                        sizingInfo.ContactId,
                        RequisitionId = tuple.Item1
                    }, commandType: CommandType.StoredProcedure);

                    return "Saved Successfully.";
                }
            }
            catch (Exception ex)
            {
                return "An error occured.";
            }
        }

    }
}
