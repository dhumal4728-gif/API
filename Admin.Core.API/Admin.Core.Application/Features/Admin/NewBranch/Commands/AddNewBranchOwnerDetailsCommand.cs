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
    public class AddNewBranchOwnerDetailsCommand : IRequest<CommandResult>
    {
        public List<GodownOwnerDetailsModel> model { get; set; }
        public int NewBranchId { get; set; }
        public int GodownId { get; set; }
        public string CreatedBy { get; set; } 
    }

    internal sealed class AddNewBranchOwnerDetailsCommandHandler : IRequestHandler<AddNewBranchOwnerDetailsCommand, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public AddNewBranchOwnerDetailsCommandHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(AddNewBranchOwnerDetailsCommand request, CancellationToken cancellationToken)
        { 

            await AddGodownOwnerDetails(request.model, "newBranch", request.GodownId,request.NewBranchId,request.CreatedBy);
             return CommandResult.Success;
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
                        ownerParam.Add("BranchName", owner.BranchName);
                        ownerParam.Add("Id", owner.Id);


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
