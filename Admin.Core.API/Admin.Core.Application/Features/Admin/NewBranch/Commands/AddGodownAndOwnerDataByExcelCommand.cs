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
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.NewBranch.Commands
{
    public class AddGodownAndOwnerDataByExcelCommand : IRequest<CommandResult>
    {
        public GodownDetailModel model { get; set; }
     }

    public class AddGodownAndOwnerDataByExcelCommandHandler : IRequestHandler<AddGodownAndOwnerDataByExcelCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public AddGodownAndOwnerDataByExcelCommandHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(AddGodownAndOwnerDataByExcelCommand request, CancellationToken cancellationToken)
        {
           // request.model.GodownDetailModel.BranchId = request.NewBranchId;

            await AddGodownDetails(request.model,"");
             return CommandResult.Success;
        }

        public async Task AddGodownDetails(GodownDetailModel model, string godownTransactionType)
        {
            try
            {
                var param = new DynamicParameters();

                using (var connection = _dbConnectionString.GetConnection())
                {

                    string currentParam = "";

                    void SafeAdd(string name, object value, DbType? dbType = null, ParameterDirection? direction = null)
                    {
                        try
                        {
                            currentParam = name;
                            if (dbType.HasValue && direction.HasValue)
                                param.Add(name, value, dbType.Value, direction.Value);
                            else
                                param.Add(name, value);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception($"Error adding parameter '{currentParam}': {ex.Message}", ex);
                        }
                    }

                    var createdBy = model.CreatedBy;
                    var BranchId = model.BranchId;
                    SafeAdd("BranchName", model.BranchName);
                    SafeAdd("BranchId", model.BranchId);
                    //SafeAdd("GodownOwnerName", model.GodownOwnerName);
                    SafeAdd("RoomTypeId", model.RoomTypeId);
                    //SafeAdd("MobileNo", model.MobileNo);
                    SafeAdd("ReplacementGodownId", model.ReplacementGodownId);
                    SafeAdd("GodownType", model.GodownType);
                    SafeAdd("RecoverAmount", model.RecoverAmount);
                    SafeAdd("RecoverPaymentType", model.RecoverPaymentType);
                    SafeAdd("RecoverChequeCopyPath", model.RecoverChequeCopyPath);
                    SafeAdd("BalanceAmount", model.BalanceAmount);
                    SafeAdd("ElectricityAmount", model.ElectricityAmount);
                    SafeAdd("ElectricityRemark", model.ElectricityRemark);
                    SafeAdd("ConstructionAmount", model.ConstructionAmount);
                    SafeAdd("ConstructionRemark", "");
                    //SafeAdd("GodownOwnerBankName", model.GodownOwnerBankName);
                    //SafeAdd("GodownOwnerBankAccountNumber", model.GodownOwnerBankAccountNumber);
                    //SafeAdd("GodownOwnerBankIFSCCode", model.GodownOwnerBankIFSCCode);
                    //SafeAdd("GodownOwnerPanNumber", model.GodownOwnerPanNumber);
                    //SafeAdd("GodownOwnerAadharNumber", model.GodownOwnerAadharNumber);
                    //SafeAdd("GodownOwnerEmailId", model.GodownOwnerEmailId);
                    SafeAdd("GodownAddress", model.GodownAddress);
                    SafeAdd("GodownStateId", model.GodownStateId);
                    SafeAdd("GodownDistrictId", model.GodownDistrictId);
                    SafeAdd("GodownCityId", model.GodownCityId);
                    SafeAdd("GodownPinCode", model.GodownPinCode);
                    //SafeAdd("OwnerAddress", model.OwnerAddress);
                    //SafeAdd("OwnerStateId", model.OwnerStateId);
                    //SafeAdd("OwnerDistrictId", model.OwnerDistrictId);
                    //SafeAdd("OwnerCityId", model.OwnerCityId);
                    //SafeAdd("OwnerPinCode", model.OwnerPinCode);
                    //SafeAdd("CheckPaymentName", model.CheckPaymentName);
                    SafeAdd("DescriptionOfPremises", model.DescriptionOfPremises);
                    SafeAdd("IsDhakkaAvailable", model.IsDhakkaAvailable);
                    SafeAdd("IsGodownInsured", model.IsGodownInsured);
                    SafeAdd("DepositAmount", model.DepositAmount);
                    SafeAdd("BrokerName", model.BrokerName);
                    SafeAdd("BrokerMobileNo", model.BrokerMobileNo);
                    SafeAdd("BrokerageCharges", model.BrokerageCharges);
                    SafeAdd("BrokerBankName", model.BrokerBankName);
                    SafeAdd("BrokerBankAccountNumber", model.BrokerBankAccountNumber);
                    SafeAdd("BrokerBankIFSCCode", model.BrokerBankIFSCCode);
                    SafeAdd("BrokerPanNumber", model.BrokerPanNumber);
                    SafeAdd("BrokerAadharNumber", model.BrokerAadharNumber);
                    SafeAdd("BrokerEmailId", model.BrokerEmailId);
                    SafeAdd("BrokerAddress", model.BrokerAddress);
                    SafeAdd("BrokerStateId", model.BrokerStateId);
                    SafeAdd("BrokerDistrictId", model.BrokerDistrictId);
                    SafeAdd("BrokerCityId", model.BrokerCityId);
                    SafeAdd("BrokerPinCode", model.BrokerPinCode);
                    SafeAdd("BrokerDocumentPath", model.BrokerDocumentPath);
                    SafeAdd("AggrementFromDate", model.AggrementFromDate);
                    SafeAdd("AggrementToDate", model.AggrementToDate);
                    SafeAdd("AggrementPeriodInMonth", model.AggrementPeriodInMonth);
                    SafeAdd("RentType", model.RentType);
                    SafeAdd("RentAmountPerMonth", model.RentAmountPerMonth);
                    SafeAdd("RentPaymentDate", model.RentPaymentDate);
                    SafeAdd("AreaUnitOfMeasure", model.AreaUnitOfMeasure);
                    SafeAdd("Area", model.Area);
                    SafeAdd("FrontSizeUnitOfMeasure", model.FrontSizeUnitOfMeasure);
                    SafeAdd("FrontSizeArea", model.FrontSizeArea);
                    SafeAdd("BuildUpUnitOfMeasure", model.BuildUpUnitOfMeasure);
                    SafeAdd("BuidUpArea", model.BuidUpArea);
                    SafeAdd("StructureId", model.StructureId);
                    SafeAdd("FlooringId", model.FlooringId);
                    SafeAdd("OtherTaxesIfAny", model.OtherTaxesIfAny);
                    SafeAdd("MaintenanceAmount", model.MaintenanceAmount);
                    SafeAdd("MaintenanceRemark", model.MaintenanceRemark);
                    SafeAdd("IncreaseTerm", model.IncreaseTerm);
                    SafeAdd("IncreasePercentage", model.IncreasePercentage);
                    SafeAdd("GodownShutterDirection", model.GodownShutterDirection);
                    SafeAdd("WashRoomLocation", model.WashRoomLocation);
                    SafeAdd("IsDrinkingWaterFacility", model.IsDrinkingWaterFacility);
                    SafeAdd("IsTDSApplicable", model.IsTDSApplicable);
                    SafeAdd("ContractDocumentPath", model.ContractDocumentPath);
                    SafeAdd("ElectricityDetailsId", model.ElectricityDetailsId);
                    SafeAdd("BillerId", model.BillerId);
                    SafeAdd("ConsumerNumber", model.ConsumerNumber);
                    SafeAdd("BUNumber", model.BUNumber);
                    SafeAdd("MeterNumber", model.MeterNumber);
                    SafeAdd("FixCharges", model.FixCharges);
                    SafeAdd("ElectricityDocumentPath", model.ElectricityDocumentPath);
                    SafeAdd("AdminApprovalRoleId", model.AdminApprovalRoleId);
                    SafeAdd("AdminApprovalName", model.AdminApprovalName);
                    SafeAdd("AdminApprovalDate", model.AdminApprovalDate);
                    SafeAdd("StatusId", model.StatusId);
                    SafeAdd("ReplacementRoomTypeId", model.ReplacementRoomTypeId);
                    SafeAdd("CreatedBy", model.CreatedBy);
                    SafeAdd("RecoveryPerson1Name", model.RecoveryPerson1Name);
                    SafeAdd("RecoveryPerson2Name", model.RecoveryPerson2Name);
                    SafeAdd("RecoveryOtherDetails", model.RecoveryOtherDetails);
                    SafeAdd("RatePerSqFtMtr", model.RatePerSqFtMtr);
                    SafeAdd("BillPaymentDate", model.BillPaymentDate);
                    SafeAdd("IsElectricityIncludedInRent", model.IsElectricityIncludedInRent);
                    SafeAdd("ParkingArea", model.ParkingArea);
                    SafeAdd("AdjustedRentMonth", model.AdjustedRentMonth);

                    //new fields

                    SafeAdd("NumberOfShutters", model.NumberOfShutters);
                    SafeAdd("ShutterRemark", model.ShutterRemark);
                    SafeAdd("WashroomForDriver", model.WashroomForDriver);
                    SafeAdd("WashroomForFemale", model.WashroomForFemale);
                    SafeAdd("WashroomForLabour", model.WashroomForLabour);
                    SafeAdd("WashroomForOfficeMale", model.WashroomForOfficeMale);
                    SafeAdd("WashroomRemark", model.WashroomRemark);
                    SafeAdd("DrinkingWaterFacility", model.DrinkingWaterFacility);
                    SafeAdd("WaterFacilityRemark", model.WaterFacilityRemark);
                    SafeAdd("NameOnBill", model.NameOnBill);
                    SafeAdd("ElectricityChargesType", model.ElectricityChargesType);
                    SafeAdd("ElectricityConnection", model.ElectricityConnection);
                    SafeAdd("ElectricityPaymentType", model.ElectricityPaymentType);
                    SafeAdd("EffectiveDate", model.EffectiveDate);
                    SafeAdd("PosessionDate", model.PosessionDate);
                    SafeAdd("RentAgreementRemark", model.RentAgreementRemark);
                    SafeAdd("GodownInsurer", model.GodownInsurer);
                    SafeAdd("InsuranceNumber", model.InsuranceNumber);
                    SafeAdd("PercPayToFranchise", model.PercPayToFranchise);


                    param.Add("GodownId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    SafeAdd("GodownTransactionType", godownTransactionType);
                     

                    SafeAdd("mode","insertAdminGodownDetailMaster");

                    await connection.ExecuteAsync(SqlConstants.Godown.SP_AdminGodownDetailMaster, param, commandType: CommandType.StoredProcedure);
                    var godownId = param.Get<int>("GodownId");


                    foreach (var owner in model.OwnerDetails)
                    {
                        var ownerParam = new DynamicParameters();
                        ownerParam.Add("BranchName", owner.BranchName);
                        ownerParam.Add("BranchId", BranchId);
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


                        ownerParam.Add("mode","insertAdminOwnerDetailsMaster");
                        await connection.ExecuteAsync(SqlConstants.Godown.SP_AddAdminOwnerDetails, ownerParam, commandType: CommandType.StoredProcedure);
                    }

                }
            }
            catch (Exception ex)
            {
                
            }
        }

        
    }
}
