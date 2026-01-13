using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.NewBranch;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.NewBranch.Commands
{
    public class AddNewBranchOtherDetailsCommand : IRequest<CommandResult>
    {
        public NewBranchOtherDetailsModel model { get; set; }
        public int NewBranchId { get; set; }
    }

    internal sealed class AddNewBranchOtherDetailsCommandHandler : IRequestHandler<AddNewBranchOtherDetailsCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public AddNewBranchOtherDetailsCommandHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(AddNewBranchOtherDetailsCommand request, CancellationToken cancellationToken)
        {
            request.model.GodownDetailModel.BranchId = request.NewBranchId;

            await AddGodownDetails(request.model.GodownDetailModel, "newBranch");
            //await SaveEmployeeDetails(request.model.NewBranchContactModel, request.NewBranchId);
            return CommandResult.Success;
        }

        public async Task AddGodownDetails(GodownDetailModel model, string godownTransactionType)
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
                    param.Add("RoomTypeId", model.RoomTypeId);
                    //param.Add("MobileNo", model.MobileNo);
                    param.Add("ReplacementGodownId", model.ReplacementGodownId);
                    param.Add("BranchName", model.BranchName);

                    param.Add("GodownType", model.GodownType);
                    param.Add("RecoverAmount", model.RecoverAmount);
                    param.Add("RecoverPaymentType", model.RecoverPaymentType);
                    param.Add("RecoverChequeCopyPath", model.RecoverChequeCopyPath);
                    param.Add("BalanceAmount", model.BalanceAmount);
                    param.Add("ElectricityAmount", model.ElectricityAmount);
                    param.Add("ElectricityRemark", model.ElectricityRemark);
                    param.Add("ConstructionAmount", model.ConstructionAmount);
                    param.Add("ConstructionRemark", "");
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
                    param.Add("GodownPinCode", model.GodownPinCode);
                    //param.Add("OwnerAddress", model.OwnerAddress);
                    //param.Add("OwnerStateId", model.OwnerStateId);
                    //param.Add("OwnerDistrictId", model.OwnerDistrictId);
                    //param.Add("OwnerCityId", model.OwnerCityId);
                    //param.Add("OwnerPinCode", model.OwnerPinCode);
                    //param.Add("CheckPaymentName", model.CheckPaymentName);
                    param.Add("DescriptionOfPremises", model.DescriptionOfPremises);
                    param.Add("IsDhakkaAvailable", model.IsDhakkaAvailable);
                    param.Add("IsGodownInsured", model.IsGodownInsured);
                    param.Add("DepositAmount", model.DepositAmount);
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
                    param.Add("AggrementFromDate", model.AggrementFromDate);
                    param.Add("AggrementToDate", model.AggrementToDate);
                    param.Add("AggrementPeriodInMonth", model.AggrementPeriodInMonth);
                    param.Add("RentType", model.RentType);
                    param.Add("RentAmountPerMonth", model.RentAmountPerMonth);
                    param.Add("RentPaymentDate", model.RentPaymentDate);
                    param.Add("AreaUnitOfMeasure", model.AreaUnitOfMeasure);
                    param.Add("Area", model.Area);
                    param.Add("FrontSizeUnitOfMeasure", model.FrontSizeUnitOfMeasure);
                    param.Add("FrontSizeArea", model.FrontSizeArea);
                    param.Add("BuildUpUnitOfMeasure", model.BuildUpUnitOfMeasure);
                    param.Add("BuidUpArea", model.BuidUpArea);
                    param.Add("StructureId", model.StructureId);
                    param.Add("FlooringId", model.FlooringId);
                    param.Add("OtherTaxesIfAny", model.OtherTaxesIfAny);
                    param.Add("MaintenanceAmount", model.MaintenanceAmount);
                    param.Add("MaintenanceRemark", model.MaintenanceRemark);
                    param.Add("IncreaseTerm", model.IncreaseTerm);
                    param.Add("IncreasePercentage", model.IncreasePercentage);
                    param.Add("GodownShutterDirection", model.GodownShutterDirection);
                    param.Add("WashRoomLocation", model.WashRoomLocation);
                    param.Add("IsDrinkingWaterFacility", model.IsDrinkingWaterFacility);
                    param.Add("IsTDSApplicable", model.IsTDSApplicable);
                    param.Add("ContractDocumentPath", model.ContractDocumentPath);
                    param.Add("ElectricityDetailsId", model.ElectricityDetailsId);
                    param.Add("BillerId", model.BillerId);
                    param.Add("ConsumerNumber", model.ConsumerNumber);
                    param.Add("BUNumber", model.BUNumber);
                    param.Add("MeterNumber", model.MeterNumber);
                    param.Add("FixCharges", model.FixCharges);
                    param.Add("ElectricityDocumentPath", model.ElectricityDocumentPath);
                    param.Add("AdminApprovalRoleId", model.AdminApprovalRoleId);
                    param.Add("AdminApprovalName", model.AdminApprovalName);
                    param.Add("AdminApprovalDate", model.AdminApprovalDate);
                    param.Add("StatusId", model.StatusId);
                    param.Add("ReplacementRoomTypeId", model.ReplacementRoomTypeId);
                    param.Add("CreatedBy", model.CreatedBy);
                    param.Add("RecoveryPerson1Name", model.RecoveryPerson1Name);
                    param.Add("RecoveryPerson2Name", model.RecoveryPerson2Name);
                    param.Add("RecoveryOtherDetails", model.RecoveryOtherDetails);
                    param.Add("RatePerSqFtMtr", model.RatePerSqFtMtr);
                    param.Add("BillPaymentDate", model.BillPaymentDate);
                    param.Add("IsElectricityIncludedInRent", model.IsElectricityIncludedInRent);
                    param.Add("ParkingArea", model.ParkingArea);
                    param.Add("AdjustedRentMonth", model.AdjustedRentMonth);

                    //new fields

                    param.Add("NumberOfShutters", model.NumberOfShutters);
                    param.Add("ShutterRemark", model.ShutterRemark);
                    param.Add("WashroomForDriver", model.WashroomForDriver);
                    param.Add("WashroomForFemale", model.WashroomForFemale);
                    param.Add("WashroomForLabour", model.WashroomForLabour);
                    param.Add("WashroomForOfficeMale", model.WashroomForOfficeMale);
                    param.Add("WashroomRemark", model.WashroomRemark);
                    param.Add("DrinkingWaterFacility", model.DrinkingWaterFacility);
                    param.Add("WaterFacilityRemark", model.WaterFacilityRemark);
                    param.Add("NameOnBill", model.NameOnBill);
                    param.Add("ElectricityChargesType", model.ElectricityChargesType);
                    param.Add("ElectricityConnection", model.ElectricityConnection);
                    param.Add("ElectricityPaymentType", model.ElectricityPaymentType);
                    param.Add("EffectiveDate", model.EffectiveDate);
                    param.Add("PosessionDate", model.PosessionDate);
                    param.Add("RentAgreementRemark", model.RentAgreementRemark);
                    param.Add("GodownInsurer", model.GodownInsurer);
                    param.Add("InsuranceNumber", model.InsuranceNumber);
                    param.Add("PercPayToFranchise", model.PercPayToFranchise);
                    param.Add("Id", model.Id);
                    param.Add("ModifiedBy", model.ModifiedBy);
                    param.Add("InhandDate", model.InhandDate);
                    param.Add("CarpetArea", model.CarpetArea);

                    param.Add("IncrementalFromDate", model.IncrementalFromDate);
                    param.Add("IncrementalToDate", model.IncrementalToDate);
                    param.Add("IncrementalAmount", model.IncrementalAmount);

                    param.Add("GodownId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    param.Add("GodownTransactionType", godownTransactionType);
                    param.Add("IsRenewal", model.IsRenewal);

                     

                    // param.Add("mode", godownTransactionType == "newBranch" ? "insertAdminGodownDetailMaster" : "insertBranchGodownDetailMaster");
                    param.Add("mode", "insertAdminGodownDetailMaster");

                    await connection.ExecuteAsync(SqlConstants.Godown.SP_AdminGodownDetailMaster, param, commandType: CommandType.StoredProcedure);

                  //  var GodownId = param.Get<int>("GodownId");

                  //  await AddGodownOwnerDetails(model.OwnerDetails, godownTransactionType, GodownId, model.BranchId, model.CreatedBy);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task AddGodownOwnerDetails(List<GodownOwnerDetailsModel> model, string godownTransactionType, int godownId, int branchId, string createdBy)
        {
            try
            {
                var param = new DynamicParameters();

                using (var connection = _dbConnectionString.GetConnection())
                {

                    foreach (var owner in model)
                    {
                        var ownerParam = new DynamicParameters();
                        ownerParam.Add("BranchId", branchId);
                        ownerParam.Add("GodownId", godownId);
                        ownerParam.Add("GodownOwnerName", owner.GodownOwnerName);
                        ownerParam.Add("CheckPaymentName", owner.CheckPaymentName);
                        ownerParam.Add("MobileNo", owner.MobileNo);
                        ownerParam.Add("BankName", owner.BankName);
                        ownerParam.Add("BankAccountNumber", owner.BankAccountNumber);
                        ownerParam.Add("BankIFSCCode", owner.BankIFSCCode);
                        ownerParam.Add("PanNo", owner.PanNo);
                        ownerParam.Add("AadharCardNo", owner.AadharCardNo);
                        ownerParam.Add("EmailId", owner.EmailId);
                        ownerParam.Add("OwnerAddress", owner.OwnerAddress);
                        ownerParam.Add("StateId", owner.StateId);
                        ownerParam.Add("DistrictId", owner.DistrictId);
                        ownerParam.Add("CityId", owner.CityId);
                        ownerParam.Add("Pincode", owner.Pincode);
                        ownerParam.Add("OwnerDocumentPath", owner.OwnerDocumentPath);
                        ownerParam.Add("RentPerPerson", owner.RentPerPerson);
                        ownerParam.Add("IsActive", owner.IsActive);
                        ownerParam.Add("CreatedBy", createdBy);
                        ownerParam.Add("GodownTransactionType", godownTransactionType);
                        ownerParam.Add("RentLinkLedger", owner.RentLinkLedger);
                        ownerParam.Add("DepositLinkLedger", owner.DepositLinkLedger);

                        //new fields

                        ownerParam.Add("CIN", owner.CIN);
                        ownerParam.Add("MOA", owner.MOA);
                        ownerParam.Add("MSME", owner.MSME);
                        ownerParam.Add("DepositPerPerson", owner.DepositPerPerson);
                        ownerParam.Add("GSTDeclaration", owner.GSTDeclaration);
                        ownerParam.Add("GSTNumber", owner.GSTNumber);
                        ownerParam.Add("IsAadharPanLinked", owner.IsAadharPanLinked);
                        ownerParam.Add("OwnershipType", owner.OwnershipType);


                        ownerParam.Add("mode", godownTransactionType == "newBranch" ? "insertAdminOwnerDetailsMaster" : "insertBranchOwnerDetailsMaster");
                        await connection.ExecuteAsync(SqlConstants.Godown.SP_AddAdminOwnerDetails, ownerParam, commandType: CommandType.StoredProcedure);
                    }
                }

            }
            catch (Exception ex)
            {
                throw;
            }

        } 
    }
}
