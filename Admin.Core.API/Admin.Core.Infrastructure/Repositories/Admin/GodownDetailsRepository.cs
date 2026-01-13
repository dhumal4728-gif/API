using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using Microsoft.AspNetCore.Server.IIS.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class GodownDetailsRepository : IGodownDetailRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public GodownDetailsRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task AddGodownDetails(GodownDetailAggregate model, string godownTransactionType)
        {
            try
            {
                var param = new DynamicParameters();

                using (var connection = _dbConnectionString.GetConnection())
                {
                    //ADD CODE TO DEACTIVATE CURRENT ROOM TYPE AND OWNER DETAILS IN CASE OF REPLACEMENT

                    //if (!string.IsNullOrEmpty(godownTransactionType))
                    //{
                    //    if (godownTransactionType.ToLower() == "replacement")
                    //    {
                    //        await connection.ExecuteAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster,
                    //            new
                    //            {
                    //                mode = "updateReplacementGodown",
                    //                BranchId = model.BranchId,
                    //                ReplacementRoomTypeId = model.ReplacementRoomTypeId,
                    //                ReplacementGodownId = model.ReplacementGodownId
                    //            }, commandType: CommandType.StoredProcedure);                            
                    //    }
                    //}

                    param.Add("BranchId", model.BranchId);
                    //param.Add("GodownOwnerName", model.GodownOwnerName);
                    param.Add("RoomTypeId", model.RoomType);
                    param.Add("MobileNo", model.MobileNo);
                    param.Add("ReplacementGodownId", model.replaceGodown);
                    param.Add("GodownType", godownTransactionType);
                    param.Add("RecoverAmount", model.RecoverAmount);
                    param.Add("RecoverPaymentType", model.recoverPaymentDetail);
                    param.Add("RecoverChequeCopyPath", model.godownImage);
                    param.Add("BalanceAmount", model.BalanceAmount);
                    param.Add("ElectricityAmount", model.ElectricityAmount);
                   // param.Add("ElectricityRemark", model.ElectricityRemark);
                    param.Add("ConstructionAmount", model.ConstructionAmount);
                    param.Add("ConstructionRemark", model.ConstructionRemark);
                    //param.Add("GodownOwnerBankName", model.GodownOwnerBankName);
                    //param.Add("GodownOwnerBankAccountNumber", model.GodownOwnerBankAccountNumber);
                    //param.Add("GodownOwnerBankIFSCCode", model.GodownOwnerBankIFSCCode);
                    //param.Add("GodownOwnerPanNumber", model.GodownOwnerPanNumber);
                    //param.Add("GodownOwnerAadharNumber", model.GodownOwnerAadharNumber);
                    //param.Add("GodownOwnerEmailId", model.GodownOwnerEmailId);
                    param.Add("GodownAddress", model.GodownAddress);
                    param.Add("GodownStateId", model.GodownStateId);
                    param.Add("GodownDistrictId", model.GodownDistrictId);
                    param.Add("GodownCityId", model.GodownCityId);
                    param.Add("GodownPinCode", model.pinCode);
                    //param.Add("OwnerAddress", model.OwnerAddress);
                    //param.Add("OwnerStateId", model.OwnerStateId);
                    //param.Add("OwnerDistrictId", model.OwnerDistrictId);
                    //param.Add("OwnerCityId", model.OwnerCityId);
                    //param.Add("OwnerPinCode", model.OwnerPinCode);
                    //param.Add("CheckPaymentName", model.CheckPaymentName);
                    param.Add("DescriptionOfPremises", model.DescriptionOfPremises);
                    param.Add("IsDhakkaAvailable", model.DhakkaAvailable);
                    param.Add("IsGodownInsured", model.godownInsured);
                    param.Add("DepositAmount", model.godowndepositAmount);
                    param.Add("BrokerName", model.BrokerName);
                    param.Add("BrokerMobileNo", model.BrokerMobileNo);
                    param.Add("BrokerageCharges", model.BrokerageCharges);
                    param.Add("BrokerBankName", model.BrokerBankName);
                    param.Add("BrokerBankAccountNumber", model.BrokerBankAccountNumber);
                    param.Add("BrokerBankIFSCCode", model.BrokerBankIFSCCode);
                    param.Add("BrokerPanNumber", model.BrokerPanNumber);
                    param.Add("BrokerAadharNumber", model.BrokerAadharNumber);
                    param.Add("BrokerEmailId", model.BrokerEmailId);
                    param.Add("BrokerAddress", model.BrokerAddress);
                    param.Add("BrokerStateId", model.BrokerStateId);
                    param.Add("BrokerDistrictId", model.BrokerDistrictId);
                    param.Add("BrokerCityId", model.BrokerCityId);
                    param.Add("BrokerPinCode", model.BrokerPinCode);
                    param.Add("BrokerDocumentPath", model.BrokerDocumentPath);
                    param.Add("AggrementFromDate", model.AgreementFromDate);
                    param.Add("AggrementToDate", model.AgreementToDate);
                    param.Add("AggrementPeriodInMonth", model.AgreementPeriodInMonth);
                    param.Add("RentType", model.RentType);
                    param.Add("RentAmountPerMonth", model.RentAmountPerMonth);
                    param.Add("RentPaymentDate", model.RentPaymentDate);
                    param.Add("AreaUnitOfMeasure", model.AreaUnitOfMeasure);
                    param.Add("Area", model.carpetArea);
                    param.Add("FrontSizeUnitOfMeasure", model.FrontSizeUnitOfMeasure);
                    param.Add("FrontSizeArea", model.FrontSizeArea);
                    param.Add("BuildUpUnitOfMeasure", model.BuildUpUnitOfMeasure);
                    param.Add("BuidUpArea", model.BuiltUpArea);
                    param.Add("StructureId", model.Structure);
                    param.Add("FlooringId", model.Flooring);
                    param.Add("OtherTaxesIfAny", model.otherTaxes);
                    param.Add("MaintenanceAmount", model.MaintenanceAmount);
                    param.Add("MaintenanceRemark", model.MaintenanceRemark);
                    param.Add("IncreaseTerm", model.IncreaseTerm);
                    param.Add("IncreasePercentage", model.incPercentage);
                    param.Add("GodownShutterDirection", model.shutterDirectn);
                    param.Add("WashRoomLocation", model.washroomLoc);
                    param.Add("IsDrinkingWaterFacility", model.waterFacility);
                    param.Add("IsTDSApplicable", model.tDSApplicatble);
                    param.Add("ContractDocumentPath", model.ContractDocumentPath);
                    param.Add("ElectricityDetailsId", model.electricityDetails);
                    param.Add("BillerId", model.billerNameId);
                    param.Add("ConsumerNumber", model.ConsumerNumber);
                    param.Add("BUNumber", model.BUNumber);
                    param.Add("MeterNumber", model.MeterNumber);
                    param.Add("FixCharges", model.FixCharges);
                    param.Add("ElectricityDocumentPath", model.electricityBill);
                    param.Add("AdminApprovalRoleId", model.AdminApprovalRoleId);
                    param.Add("AdminApprovalName", model.AdminApprovalName);
                    param.Add("AdminApprovalDate", model.AdminApprovalDate);
                    param.Add("StatusId", model.StatusId);
                    param.Add("ReplacementRoomTypeId", model.replaceRoomType);
                    param.Add("CreatedBy", model.CreatedBy);
                    param.Add("RecoveryPerson1Name", model.RecoveryPerson1Name);
                    param.Add("RecoveryPerson2Name", model.RecoveryPerson2Name);
                    param.Add("RecoveryOtherDetails", model.CashPaymentDetails);
                    param.Add("RatePerSqFtMtr", model.Rate);
                    param.Add("BillPaymentDate", model.BillPaymentDate);
                    param.Add("IsElectricityIncludedInRent", model.isIncludedInRent);
                    param.Add("ParkingArea", model.ParkingArea);
                    param.Add("AdjustedRentMonth", model.AdjustRentMonth);
                    param.Add("GodownId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    param.Add("GodownTransactionType", godownTransactionType);

                    param.Add("mode", "insertBranchGodownDetailMaster");




                    await connection.ExecuteAsync(SqlConstants.Godown.SP_AdminGodownDetailMaster, param, commandType: CommandType.StoredProcedure);

                    var godownId = param.Get<int>("GodownId");

                    //await connection.ExecuteAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, new { mode = "updateAddReplaceGodownOwner", GodownId = godownId,  }, commandType: CommandType.StoredProcedure);
                    foreach (var owner in model.OwnerDetails)
                    {
                        var ownerParam = new DynamicParameters();
                        ownerParam.Add("BranchId", model.BranchId);
                        ownerParam.Add("GodownId", godownId);
                        ownerParam.Add("GodownOwnerName", owner.GodownOwnerName);
                        ownerParam.Add("CheckPaymentName", owner.CheckPaymentName);
                        ownerParam.Add("MobileNo", owner.mobile);
                        ownerParam.Add("BankName", owner.BankName);
                        ownerParam.Add("BankAccountNumber", owner.BankAccountNumber);
                        ownerParam.Add("BankIFSCCode", owner.ifscCode);
                        ownerParam.Add("PanNo", owner.Pan);
                        ownerParam.Add("AadharCardNo", owner.aadhar);
                        ownerParam.Add("EmailId", owner.EmailId);
                        ownerParam.Add("OwnerAddress", owner.OwnerAddress);
                        ownerParam.Add("StateId", owner.StateId);
                        ownerParam.Add("DistrictId", owner.DistrictId);
                        ownerParam.Add("CityId", owner.CityId);
                        ownerParam.Add("Pincode", owner.ownerPinCode);
                        ownerParam.Add("OwnerDocumentPath", owner.ownerCheckFile);
                        ownerParam.Add("RentPerPerson", owner.RentPerPerson);
                        ownerParam.Add("IsActive", owner.IsActive);
                        ownerParam.Add("CreatedBy", model.CreatedBy);
                        ownerParam.Add("GodownTransactionType", godownTransactionType);
                        ownerParam.Add("mode", "insertBranchOwnerDetailsMaster");
                        await connection.ExecuteAsync(SqlConstants.Godown.SP_AddAdminOwnerDetails, ownerParam, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task UpdateGodownDetails(GodownDetailAggregate model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("BranchId", model.BranchId);
                    //param.Add("GodownOwnerName", model.GodownOwnerName);
                    param.Add("RoomType", model.RoomType);
                    //param.Add("MobileNo", model.MobileNo);
                    //param.Add("GodownOwnerBankName", model.GodownOwnerBankName);
                    //param.Add("GodownOwnerBankAccountNumber", model.GodownOwnerBankAccountNumber);
                    //param.Add("GodownOwnerBankIFSCCode", model.GodownOwnerBankIFSCCode);
                    //param.Add("GodownOwnerPanNumber", model.GodownOwnerPanNumber);
                    //param.Add("GodownOwnerAadharNumber", model.GodownOwnerAadharNumber);
                    //param.Add("GodownOwnerEmailId", model.GodownOwnerEmailId);
                    param.Add("GodownAddress", model.GodownAddress);
                    param.Add("GodownStateId", model.GodownStateId);
                    param.Add("GodownDistrictId", model.GodownDistrictId);
                    param.Add("GodownCityId", model.GodownCityId);
                    param.Add("GodownPinCode", model.pinCode);
                    //param.Add("OwnerAddress", model.OwnerAddress);
                    //param.Add("OwnerStateId", model.OwnerStateId);
                    //param.Add("OwnerDistrictId", model.OwnerDistrictId);
                    //param.Add("OwnerCityId", model.OwnerCityId);
                    //param.Add("OwnerPinCode", model.OwnerPinCode);
                    //param.Add("CheckPaymentName", model.CheckPaymentName);
                    param.Add("DescriptionOfPremises", model.DescriptionOfPremises);
                    param.Add("IsDhakkaAvailable", model.DhakkaAvailable);
                    param.Add("IsGodownInsured", model.godownInsured);
                    param.Add("BrokerName", model.BrokerName);
                    param.Add("BrokerMobileNo", model.BrokerMobileNo);
                    param.Add("BrokerageCharges", model.BrokerageCharges);
                    param.Add("BrokerBankName", model.BrokerBankName);
                    param.Add("BrokerBankAccountNumber", model.BrokerBankAccountNumber);
                    param.Add("BrokerBankIFSCCode", model.BrokerBankIFSCCode);
                    param.Add("BrokerPanNumber", model.BrokerPanNumber);
                    param.Add("BrokerAadharNumber", model.BrokerAadharNumber);
                    param.Add("BrokerEmailId", model.BrokerEmailId);
                    param.Add("BrokerAddress", model.BrokerAddress);
                    param.Add("BrokerStateId", model.BrokerStateId);
                    param.Add("BrokerDistrictId", model.BrokerDistrictId);
                    param.Add("BrokerCityId", model.BrokerCityId);
                    param.Add("BrokerPinCode", model.BrokerPinCode);
                    //param.Add("BrokerDocumentPath", model.BrokerDocumentPath);
                    param.Add("AggrementFromDate", model.AgreementFromDate);
                    param.Add("AggrementToDate", model.AgreementToDate);
                    param.Add("AggrementPeriodInMonth", model.AgreementPeriodInMonth);
                    param.Add("RentType", model.RentType);
                    param.Add("RentAmountPerMonth", model.RentAmountPerMonth);
                    param.Add("RentPaymentDate", model.RentPaymentDate);
                    param.Add("AreaUnitOfMeasure", model.AreaUnitOfMeasure);
                    param.Add("Area", model.Area);
                    param.Add("FrontSizeUnitOfMeasure", model.FrontSizeUnitOfMeasure);
                    param.Add("FrontSizeArea", model.FrontSizeArea);
                    param.Add("BuildUpUnitOfMeasure", model.BuildUpUnitOfMeasure);
                    param.Add("BuidUpArea", model.BuiltUpArea);
                    param.Add("Structure", model.Structure);
                    param.Add("Flooring", model.Flooring);
                    param.Add("OtherTaxesIfAny", model.otherTaxes);
                    param.Add("MaintenanceAmount", model.MaintenanceAmount);
                    param.Add("MaintenanceRemark", model.MaintenanceRemark);
                    param.Add("IncreaseTerm", model.IncreaseTerm);
                    param.Add("IncreasePercentage", model.incPercentage);
                    param.Add("GodownShutterDirection", model.shutterDirectn);
                    param.Add("WashRoomLocation", model.washroomLoc);
                    param.Add("IsDrinkingWaterFacility", model.waterFacility);
                    param.Add("IsTDSApplicable", model.tDSApplicatble);
                    param.Add("ContractDocumentPath", model.ContractDocumentPath);
                    param.Add("ElectricityDetails", model.electricityDetails);
                    param.Add("BillerName", model.BillerName);
                    param.Add("ConsumerNumber", model.ConsumerNumber);
                    param.Add("BUNumber", model.BUNumber);
                    param.Add("MeterNumber", model.MeterNumber);
                    param.Add("FixCharges", model.FixCharges);
                    //param.Add("ElectricityDocumentPath", model.ElectricityDocumentPath);
                    param.Add("ModifiedBy", model.ModifiedBy);
                    param.Add("Id", model.Id);
                    param.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Godown.SP_AdminGodownDetailMaster, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetAllGodownDetails()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_AdminGodownDetailMaster, new { mode = nameof(SqlMode.All) }, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetGodownRoomReplacementList(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                       // mode = "godownRoomReplacementList",
                        ApprovalOfficerId = pagination.ApprovalOfficerId,
                        RoleId = pagination.RoleId,                       
                        SearchText = pagination.SearchText,
                        SortDirection = pagination.SortDirection,
                        SortProperty = pagination.SortProperty,
                        CurrentPage = pagination.CurrentPage,
                        PerPage = pagination.PerPage,
                        Mode = "godownRoomReplacementList",
                        CreatedBy = pagination.CreatedBy
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<dynamic> GetAddReplacementGodownListById(int branchId, int godownId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownOwnerDetailsList = await connection.QueryMultipleAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "addReplacementGodownById",
                        BranchId = branchId,
                        GodownId = godownId
                    }, commandType: CommandType.StoredProcedure);

                    var godownList = godownOwnerDetailsList.Read<dynamic>().FirstOrDefault();
                    godownList.OwnerDetails = godownOwnerDetailsList.Read<dynamic>().ToList();

                    return godownList;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<dynamic> GetGodownDetailsList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownList",
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetGodownReplacementList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownReplacementList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownReplacementList",
                    }, commandType: CommandType.StoredProcedure);

                    return godownReplacementList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetGodownOwnerDetailsList(int roleId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownOwnerDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownOwnerDetailsList",
                        RoleId = roleId
                    }, commandType: CommandType.StoredProcedure);

                    return godownOwnerDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetGodownOwnerDetailsListById(int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownOwnerDetailsList = await connection.QueryMultipleAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownOwnerDetailsListById",
                        BranchId = branchId
                    }, commandType: CommandType.StoredProcedure);

                    var godownList = godownOwnerDetailsList.Read<dynamic>().FirstOrDefault();
                    godownList.OwnerDetails = godownOwnerDetailsList.Read<dynamic>().ToList();

                    return godownList;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetReplaceGodownBranch()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "replaceGodownBranch",
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetReplaceGodownRoomType(int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "replaceGodownRoomType",
                        BranchId = branchId
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }

        public async Task<dynamic> GetBranchRoomDetailsByType(int branchId, int roomTypeId, int godownId)
        {
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    var result = await conn.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "getBranchRoomDetailsByType",
                        BranchId = branchId,
                        RoomTypeId = roomTypeId,
                        GodownId = godownId
                    }, commandType: CommandType.StoredProcedure);

                    return result.FirstOrDefault();
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }

        }

        public async Task GetAddReplaceGodownAdminApprovale(GodownDetailAggregate model)
        {
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();

                    param.Add("BrokerName", model.BrokerName);
                    param.Add("BrokerMobileNo", model.BrokerMobileNo);
                    param.Add("BrokerageCharges", model.BrokerageCharges);
                    param.Add("BrokerBankName", model.BrokerBankName);
                    param.Add("BrokerBankAccountNumber", model.BrokerBankAccountNumber);
                    param.Add("BrokerBankIFSCCode", model.BrokerBankIFSCCode);
                    param.Add("BrokerPanNumber", model.BrokerPanNumber);
                    param.Add("BrokerAadharNumber", model.BrokerAadharNumber);
                    param.Add("BrokerEmailId", model.BrokerEmailId);
                    param.Add("BrokerAddress", model.BrokerAddress);
                    param.Add("BrokerStateId", model.BrokerStateId);
                    param.Add("BrokerDistrictId", model.BrokerDistrictId);
                    param.Add("BrokerCityId", model.BrokerCityId);
                    param.Add("BrokerPinCode", model.BrokerPinCode);
                    param.Add("BrokerDocumentPath", model.BrokerDocumentPath);
                    param.Add("MaintenanceAmount", model.MaintenanceAmount);
                    param.Add("MaintenanceRemark", model.MaintenanceRemark);
                    param.Add("ConstructionAmount", model.ConstructionAmount);
                    //param.Add("ConstructionRemark", model.ConstructionRemarks);
                    param.Add("StatusId", model.StatusId);
                    param.Add("BranchId", model.BranchId);
                    param.Add("GodownId", model.Id);
                    param.Add("ModifiedBy", model.ModifiedBy);
                    param.Add("ReplacementGodownId", model.replaceGodown);
                    param.Add("RoleId", model.RoleId);
                    param.Add("GodownType", model.GodownType);
                    param.Add("Id", model.Id);
                    param.Add("Remarks", model.Remarks);
                    // param.Add("ActualBalanceAmount", model.ActualBalanceAmount); //cmnt by abhi
                    param.Add("mode", "getAddReplaceGodownAdminApprovale");

                    await conn.ExecuteAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (SqlException sqlEx)
            {
                throw sqlEx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task GodownOwnerApprovel(GodownDetailAggregate model)
        {
            try
            {
                using (var conn = _dbConnectionString.GetAdminConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("BrokerName", model.BrokerName);
                    param.Add("BrokerMobileNo", model.BrokerMobileNo);
                    param.Add("BrokerageCharges", model.BrokerageCharges);
                    param.Add("BrokerBankName", model.BrokerBankName);
                    param.Add("BrokerBankAccountNumber", model.BrokerBankAccountNumber);
                    param.Add("BrokerBankIFSCCode", model.BrokerBankIFSCCode);
                    param.Add("BrokerPanNumber", model.BrokerPanNumber);
                    param.Add("BrokerAadharNumber", model.BrokerAadharNumber);
                    param.Add("BrokerEmailId", model.BrokerEmailId);
                    param.Add("BrokerAddress", model.BrokerAddress);
                    param.Add("BrokerStateId", model.BrokerStateId);
                    param.Add("BrokerDistrictId", model.BrokerDistrictId);
                    param.Add("BrokerCityId", model.BrokerCityId);
                    param.Add("BrokerPinCode", model.BrokerPinCode);
                    param.Add("BrokerDocumentPath", model.BrokerDocumentPath);
                    param.Add("MaintenanceAmount", model.MaintenanceAmount);
                    param.Add("MaintenanceRemark", model.MaintenanceRemark);
                    param.Add("StatusId", model.StatusId);
                    param.Add("ModifiedBy", model.ModifiedBy);
                    param.Add("BranchId", model.BranchId);
                    param.Add("mode", "godownOwnerApprovale");

                    await conn.ExecuteAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, param, commandType: CommandType.StoredProcedure);

                }
            }
            catch (SqlException sqlEx)
            {
                throw sqlEx;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> CheckIfGodownRequestExists(int branchId, int roomTypeId, int replacementGodownId)
        {
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    var result = await conn.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "checkIfGodownRequestExists",
                        BranchId = branchId,
                        RoomTypeId = roomTypeId,
                        ReplacementGodownId = replacementGodownId
                    }, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<dynamic> SaveGodownRentPaymentDetails(BranchRentPaymentModel model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var param = new DynamicParameters();
                    param.Add("BranchGodownId", model.BranchGodownId);
                    param.Add("BranchId", model.BranchId);
                    param.Add("RentAmount", model.RentAmount);
                    param.Add("VoucherNo", model.VoucherNo);
                    param.Add("VoucherDate", model.VoucherDate);
                    param.Add("RentMonth", model.RentMonth);
                    param.Add("Remarks", model.Remarks);
                    param.Add("StatusId", model.StatusId);
                    param.Add("CreatedBy", model.CreatedBy);
                    param.Add("FinancialYear", model.RentFinancialYear);
                    param.Add("mode", "godownRentPaymentApproval");

                    await connection.ExecuteAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, param, commandType: CommandType.StoredProcedure);
                    var re = new
                    {
                        Status = 200,
                        Message = ""
                    };
                    return re;
                }
            }
            catch (Exception ex)
            {
                var re = new
                {
                    Status = 500,
                    Message = ex.Message
                };
                return re;
            }
        }

        public async Task<dynamic> AddReplaceGoDownPaging(string user, int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "pagingData",
                        BranchId = branchId,
                        CreatedBy = user
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> BranchGodownHoldOrReleasePayment(int statusId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownHoldOrReleasePaymentMaster, new
                    { 
                        BranchId = statusId,
                        financialyear = "2025-26"
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GodownReplacementGMApprovalList(string loginId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        CreatedBy = loginId,
                        Mode = "GodownReplacementGMApprovalList"
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> ApproveReplacementGodown(int godownId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        Id = godownId,
                        Mode = "ApproveGodownByGM"
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<dynamic> GetAccountReleaseRentPayment(string financialYear)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "accountReleaseRentPayment",
                        FinancialYear = financialYear
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetGodownOwnerMasterData()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownOwnerMaster" 
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetAdminGOdownMaster(int godownId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "GetAdminGOdownMaster",
                        id = godownId
                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> GetNewBranchMultipleOwnerMaster(string owners)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownDetailsList = await connection.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "GetNewBranchOwnerDetails",
                        owners = owners

                    }, commandType: CommandType.StoredProcedure);

                    return godownDetailsList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dynamic> InsertGodownRentPaymentStatus(List<InsertPaymentStatusModel> model)
        {
            try
            {
                for (int i = 0; i < model.Count; i++)
                {
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        var param = new DynamicParameters();
                        param.Add("Id", model[i].Id);

                        param.Add("NewBranchId", model[i].NewbranchId);  
                        param.Add("BranchGodownId", model[i].BranchGodownId);
                        param.Add("BranchName", model[i].BranchName);
                        param.Add("AgreementFromDate", model[i].AgreementFromDate);
                        param.Add("AgreementToDate", model[i].AgreementToDate);
                        param.Add("EffectiveDate", model[i].EffectiveDate);
                        param.Add("RoomType", model[i].RoomType);
                        param.Add("GodownOwnerName", model[i].GodownOwnerName);
                        param.Add("GodownAddress", model[i].GodownAddress);
                        param.Add("RentType", model[i].RentType);
                        param.Add("RentAmount", model[i].RentAmount);
                        param.Add("GSTAmount", model[i].GSTAmount); 
                        param.Add("TDSAmount", model[i].TDSAmount);
                        param.Add("NetRentAmount", model[i].NetRentAmount); 
                        param.Add("HoldOrReleaseAction", model[i].HoldOrReleaseAction);
                        param.Add("Reason", model[i].Reason);
                        param.Add("Date", model[i].Date);
                        param.Add("FromDate", model[i].FromDate);
                        param.Add("ToDate", model[i].ToDate);
                        param.Add("RentMonth", model[i].RentMonth);
                        param.Add("FinancialYear", model[i].FinancialYear);
                        param.Add("Remark", model[i].Remark);
                        param.Add("CreatedBy", model[i].CreatedBy);
                        param.Add("Mode", model[i].Mode);
                        param.Add("DepositAmount", model[i].DepositAmount);
                        param.Add("NetDepositAmount", model[i].NetDepositAmount);
                        param.Add("NumberOfDaysToPay", model[i].NumberOfDaysToPay);
                        param.Add("TotalRentToPayForCurrentMonth", model[i].TotalRentToPayForCurrentMonth);
                        param.Add("GodownOwnerId", model[i].GodownOwnerId);
                        param.Add("IsAdminApproved", model[i].IsAdminApproved);
                        param.Add("IsPartialPayment", model[i].IsPartialPayment);
                        param.Add("PartialPaymentAmount", model[i].PartialPaymentAmount);
                        param.Add("RemainingAmount", model[i].RemainingAmount);

                        param.Add("IsExtraAmtApplicable", model[i].IsExtraAmtApplicable); 
                        param.Add("ExtraRent", model[i].ExtraRent); 
                        param.Add("ExtraGst", model[i].ExtraGst);
                        param.Add("ExtraTds", model[i].ExtraTds);
                        param.Add("ExtraNetRentAmount", model[i].ExtraNetRentAmount);
                        param.Add("ExtraRemark", model[i].ExtraRemark);
                         


                        await connection.ExecuteAsync(SqlConstants.Godown.SP_InsertGodownRentPaymentStatusMaster, param, commandType: CommandType.StoredProcedure);

                    }
                }
                var re = new
                {
                    Status = 200
                };
                return re;
            }
            catch (Exception ex)
            {
                var re = new
                {
                    Status = 500
                };
                return re;
            }
        }

        public async Task<dynamic> RentAccountEffectPush(int RentPaymentStatusId)
        {
            try
            {
                
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        var param = new DynamicParameters();
                        param.Add("RentPaymentStatusId", RentPaymentStatusId);
                        param.Add("Mode", "RentAccountEffectPush");


                    await connection.ExecuteAsync(SqlConstants.Godown.SP_InsertGodownRentPaymentStatusMaster, param, commandType: CommandType.StoredProcedure);

                    }
               
                var re = new
                {
                    Status = 200
                };
                return re;
            }
            catch (Exception ex)
            {
                var re = new
                {
                    Status = 500
                };
                return re;
            }
        }

        public async Task<dynamic> InsertGodownDepositPaymentStatus(List<InsertPaymentStatusModel> model)
        {
            try
            {
                for (int i = 0; i < model.Count; i++)
                {
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        var param = new DynamicParameters();
                        param.Add("NewBranchId", model[i].NewbranchId);
                        param.Add("BranchGodownId", model[i].BranchGodownId);
                        param.Add("BranchName", model[i].BranchName);
                        param.Add("AgreementFromDate", model[i].AgreementFromDate);
                        param.Add("AgreementToDate", model[i].AgreementToDate);
                        param.Add("EffectiveDate", model[i].EffectiveDate);
                        param.Add("RoomType", model[i].RoomType);
                        param.Add("GodownOwnerName", model[i].GodownOwnerName);
                        param.Add("GodownAddress", model[i].GodownAddress);
                        param.Add("RentType", model[i].RentType);
                        param.Add("RentAmount", model[i].RentAmount);
                        param.Add("GSTAmount", model[i].GSTAmount);
                        param.Add("TDSAmount", model[i].TDSAmount);
                        param.Add("NetRentAmount", model[i].NetRentAmount);
                        param.Add("HoldOrReleaseAction", model[i].HoldOrReleaseAction);
                        param.Add("Reason", model[i].Reason);
                        param.Add("Date", model[i].Date);
                        param.Add("FromDate", model[i].FromDate);
                        param.Add("ToDate", model[i].ToDate);
                        param.Add("RentMonth", model[i].RentMonth);
                        param.Add("FinancialYear", model[i].FinancialYear);
                        param.Add("Remark", model[i].Remark);
                        param.Add("CreatedBy", model[i].CreatedBy);
                        param.Add("Mode", model[i].Mode);
                        param.Add("DepositAmount", model[i].DepositAmount);
                        param.Add("NetDepositAmount", model[i].NetDepositAmount);

                        await connection.ExecuteAsync(SqlConstants.Godown.SP_InsertGodownRentPaymentStatusMaster, param, commandType: CommandType.StoredProcedure);

                    }
                }
                var re = new
                {
                    Status = 200
                };
                return re;
            }
            catch (Exception ex)
            {
                var re = new
                {
                    Status = 500
                };
                return re;
            }
        }

        public async Task<dynamic> InsertGodownAccountRentPaymentDoneStatus(List<InsertPaymentStatusModel> model)
        {
            try
            {
                for (int i = 0; i < model.Count; i++)
                {
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        var param = new DynamicParameters();
                        param.Add("NewBranchId", model[i].NewbranchId);
                        param.Add("BranchGodownId", model[i].BranchGodownId);
                        param.Add("BranchName", model[i].BranchName);
                        param.Add("AgreementFromDate", model[i].AgreementFromDate);
                        param.Add("AgreementToDate", model[i].AgreementToDate);
                        param.Add("EffectiveDate", model[i].EffectiveDate);
                        param.Add("RoomType", model[i].RoomType);
                        param.Add("GodownOwnerName", model[i].GodownOwnerName);
                        param.Add("GodownAddress", model[i].GodownAddress);
                        param.Add("RentType", model[i].RentType);
                        param.Add("RentAmount", model[i].RentAmount);
                        param.Add("GSTAmount", model[i].GSTAmount);
                        param.Add("TDSAmount", model[i].TDSAmount);
                        param.Add("NetRentAmount", model[i].NetRentAmount);
                        param.Add("HoldOrReleaseAction", model[i].HoldOrReleaseAction);
                        param.Add("Reason", model[i].Reason);
                        param.Add("Date", model[i].Date);
                        param.Add("FromDate", model[i].FromDate);
                        param.Add("ToDate", model[i].ToDate);
                        param.Add("RentMonth", model[i].RentMonth);
                        param.Add("FinancialYear", model[i].FinancialYear);
                        param.Add("Remark", model[i].Remark);
                        param.Add("CreatedBy", model[i].CreatedBy);
                        param.Add("NumberOfDaysToPay", model[i].NumberOfDaysToPay);
                        param.Add("TotalRentToPayForCurrentMonth", model[i].TotalRentToPayForCurrentMonth);
                        param.Add("GodownOwnerId", model[i].GodownOwnerId);
                        param.Add("CurrentOrExtra", model[i].CurrentOrExtra);

                         
                        await connection.ExecuteAsync(SqlConstants.Godown.SP_InsertGodownAccountRentPaymentDoneStatusMaster, param, commandType: CommandType.StoredProcedure);

                    }
                }
                var re = new
                {
                    Status = 200
                };
                return re;
            }
            catch (Exception ex)
            {
                var re = new
                {
                    Status = 500
                };
                return re;
            }
        }

        public async Task<dynamic> GetGodownMasterListForEdit()
        {
            try
            {
                using (var conn = _dbConnectionString.GetConnection())
                {
                    var result = await conn.QueryAsync<dynamic>(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "GetGodownMasterListForEdit" 
                    }, commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}