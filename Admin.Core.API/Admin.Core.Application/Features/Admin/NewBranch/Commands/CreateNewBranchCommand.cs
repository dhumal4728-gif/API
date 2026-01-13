using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.NewBranch;
using Admin.Core.Domain.Model.Admin.AreaRepository;
using Admin.Core.Domain.Model.Admin.BranchRepository;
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
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Features.Admin.NewBranch.Commands
{
    public class CreateNewBranchCommand : IRequest<CommandResult>
    {
        public NewBranchModel model { get; set; }
        
    }

    internal sealed class CreateNewBranchCommandHandler : IRequestHandler<CreateNewBranchCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
 

        public CreateNewBranchCommandHandler(IDbConnectionString dbConnectionString )
        {
            _dbConnectionString = dbConnectionString;
         }

        public async Task<CommandResult> Handle(CreateNewBranchCommand request, CancellationToken cancellationToken)
        {
 
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Name", request.model.Name);
                    dynamicParams.Add("BranchType", request.model.BranchType);
                    dynamicParams.Add("BranchCode", request.model.BranchCode);
                    dynamicParams.Add("ControllingBranch", request.model.ControllingBranch);
                    dynamicParams.Add("StateId", request.model.StateId);
                    dynamicParams.Add("DistrictId", request.model.DistrictId);
                    dynamicParams.Add("CityId", request.model.CityId);
                    dynamicParams.Add("AreaId", request.model.AreaId);
                    dynamicParams.Add("Address", request.model.Address);
                    dynamicParams.Add("Pincode", request.model.Pincode);
                    dynamicParams.Add("CreatedBy", request.model.CreatedBy);
                    dynamicParams.Add("ControllingHub", request.model.ControllingHub);
                    dynamicParams.Add("BranchDocument", request.model.BranchDocument);
                    dynamicParams.Add("DepositAmount", request.model.DepositAmount);
                    dynamicParams.Add("RentPerMonth", request.model.RentPerMonth);
                    dynamicParams.Add("loginUserId", request.model.LoginUserId);
                    dynamicParams.Add("CompanyContriPerc", request.model.CompanyContriPerc); 
                    dynamicParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));
                    dynamicParams.Add("branchId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.Execute(SqlConstants.Branch.SP_NewBranchMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                    var newBranchId = dynamicParams.Get<int>("branchId");

                    AddRequisition(request.model.Requisition, request.model.CreatedBy, newBranchId,   request.model.LoginUserId);
                    await SaveEmployeeDetails(request.model.NewBranchContactModel, newBranchId);

                    return CommandResult.Success;
                }
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<bool> SaveEmployeeDetails(List<ContactModel> request, int NewBranchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();

                    if (request.Count > 0)
                    {
                        foreach (var userItem in request)
                        {
                            var empParams = new DynamicParameters();
                            empParams.Add("BranchId", NewBranchId);
                            empParams.Add("Designation", userItem.Designation);
                            empParams.Add("FirstName", userItem.FirstName);
                            empParams.Add("MiddleName", userItem.MiddleName);
                            empParams.Add("LastName", userItem.LastName);
                            empParams.Add("PhoneNo", userItem.PhoneNo);
                            empParams.Add("EmailId", userItem.EmailId);
                            empParams.Add("DateOfBirth", userItem.DateOfBirth);
                            empParams.Add("JoiningDate", userItem.JoiningDate);
                            empParams.Add("Role", userItem.Role);
                            empParams.Add("PrimaryAddress", userItem.PrimaryAddress);
                            empParams.Add("Pan", userItem.Pan);
                            empParams.Add("OperatingBranch", userItem.OperatingBranch);
                            dynamicParams.Add("ControllingHub", userItem.OperatingBranch);
                            // dynamicParams.Add("ControllingHubName", user.ControllingHubName);
                            empParams.Add("IsActive", true);
                            empParams.Add("CreatedBy", userItem.CreatedBy);
                            empParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));
                            connection.Execute(SqlConstants.Branch.SP_NewBranchEmployeeMaster, empParams, commandType: CommandType.StoredProcedure);

                        }
                    }
                }
                return true;

            }
            catch (Exception ex)
            {
                 return false;
            }
        }

        public Tuple<int, string> AddRequisition(RequisitionModel requisition, string CreatedBy,int branchId, int loginUserId)
        {
            string requisitionNumber = string.Empty;
            int requisitionId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    connection.Open();
 
                        try
                        {
                            var dynamicParams = new DynamicParameters();
                            dynamicParams.Add("RequisitionDate", requisition.RequisitionDate);
                            dynamicParams.Add("RequisitionName", requisition.RequisitionName);
                            dynamicParams.Add("RequisitionDesignation", requisition.RequisitionDesignation);
                            dynamicParams.Add("BranchId", branchId);
                            dynamicParams.Add("BranchType", requisition.BranchType);
                            dynamicParams.Add("PurchaseType", requisition.PurchaseType);
                            dynamicParams.Add("CreatedBy", CreatedBy);
                            dynamicParams.Add("FinancialYear", "2025-26");
                            dynamicParams.Add("Department", requisition.Department);
                            dynamicParams.Add("ImagePath", requisition.ImagePath);
                            dynamicParams.Add("RequestType", requisition.RequestType);
                            dynamicParams.Add("IsFranchisee", requisition.IsFranchisee);
                            dynamicParams.Add("RequisitionNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                            dynamicParams.Add("ReqId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                            if (branchId != 0)
                            {
                                connection.Execute(SqlConstants.Requisition.SP_NewBranchAddRequisition, dynamicParams, commandType: CommandType.StoredProcedure);
                            }
                            

                            requisitionNumber = dynamicParams.Get<string>("RequisitionNumber");
                            requisitionId = dynamicParams.Get<int>("ReqId");

                            var adminAssetsTotalAmount = Math.Round(requisition.RequisitionItems.Where(x => x.CategoryId == 1).Sum(x => x.Quantity * x.PerUnitPrice), 2);

                            if (!string.IsNullOrEmpty(requisitionNumber) && requisitionId != 0)
                            {
                                foreach (var requisitionItem in requisition.RequisitionItems)
                                {
                                    var requisitionItemParams = new DynamicParameters();
                                    requisitionItemParams.Add("RequisitionId", requisitionId);
                                    requisitionItemParams.Add("RequisitionNumber", requisitionNumber);
                                    requisitionItemParams.Add("CategoryId", requisitionItem.CategoryId);
                                    requisitionItemParams.Add("SubCategoryId", requisitionItem.SubCategoryId);
                                    requisitionItemParams.Add("BranchId", branchId);
                                    requisitionItemParams.Add("RequestType", requisitionItem.RequestType);
                                    requisitionItemParams.Add("ItemId", requisitionItem.ItemId);
                                    requisitionItemParams.Add("Quantity", requisitionItem.Quantity);
                                    requisitionItemParams.Add("BranchOpeningStock", requisitionItem.OpeningStock);
                                    requisitionItemParams.Add("Reason", requisitionItem.Reason);
                                    requisitionItemParams.Add("CreatedBy", CreatedBy);
                                    requisitionItemParams.Add("AdminAssetsTotal", adminAssetsTotalAmount);
                                    requisitionItemParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));
                                    if (branchId != 0)
                                    {
                                        requisitionItemParams.Add("LoginUserId", loginUserId);
                                        connection.Execute(SqlConstants.Requisition.SP_NewBranchAddRequisitionItems, requisitionItemParams, commandType: CommandType.StoredProcedure);
                                    }
                                    else
                                    {
                                        requisitionItemParams.Add("AssetCode", requisitionItem.AssetCode);
                                        requisitionItemParams.Add("UniqueAssetCode", requisitionItem.UniqueAssetCode);
                                        requisitionItemParams.Add("UserId", requisitionItem.UserId);
                                        requisitionItemParams.Add("ImageName", requisitionItem.ImageName);
                                        connection.Execute(SqlConstants.Requisition.SP_AddRequisitionItems, requisitionItemParams, commandType: CommandType.StoredProcedure);
                                    }
                                }

                               

                                if (requisition.RequisitionItems.Count > 0)
                                { 
                                    var stationaryItemCount = requisition.RequisitionItems.Where(x => x.CategoryId == 2 || x.CategoryId == 3 || x.CategoryId == 9 || x.CategoryId == 11).Count();
                                    var requisitionCount = requisition.RequisitionItems.Count;

                                    UpdateRequisitionStatus(stationaryItemCount, requisitionCount, requisitionId, requisition.IsFranchisee, requisition.RequisitionItems.Select(x => x.CategoryId).FirstOrDefault());
                                }
                            }
                        }
                        catch (Exception)
                        {
                            
                            throw;
                        }
                  
                }
            }
            catch (SqlException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            return new Tuple<int, string>(requisitionId, requisitionNumber);
        }

        private void UpdateRequisitionStatus(int stationaryItemCount, int requisitionCount, int requisitionId, bool isFranchisee, int categoryId)
        {
            try
            {
                if (!isFranchisee)
                {
                    using (var connection = _dbConnectionString.GetConnection())
                    {
                        connection.Open();
                        using (var transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                connection.Execute(SqlConstants.Requisition.SP_RequisitionMaster,
                                    new
                                    {
                                        mode = "requisitionStatusUpdate",
                                        StatusId = (stationaryItemCount == requisitionCount) ? 2 : 1,
                                        Id = requisitionId,
                                        CategoryId = categoryId
                                    },
                                    commandType: CommandType.StoredProcedure, transaction: transaction);
                                transaction.Commit();
                            }
                            catch (Exception)
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
