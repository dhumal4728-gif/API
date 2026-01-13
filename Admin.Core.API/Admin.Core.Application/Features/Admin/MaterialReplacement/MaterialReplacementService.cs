using Admin.Core.Domain.Model.Admin.ItemRepository;
using Admin.Core.Infrastructure.Connection;
using AutoMapper;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Repositories.Admin;
using Admin.Core.Application.Common.Core;
using System.Threading.Tasks;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Linq;
using System.Data;
using Admin.Core.Domain.Model.Admin.MaterialRepairRepository;
using System.Collections.Generic;
using Admin.Core.Application.Models.Admin.MaterialReplacement;


namespace Admin.Core.Application.Features.Admin.MaterialReplacement
{
    public class MaterialReplacementService
    {
        
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;
        private readonly IMapper _mapper;
        private readonly IMaterialRepairScrapRepository _materialRepairScrapRepository;
        public MaterialReplacementService(IDbConnectionString dbConnectionString, ILog log, IMaterialRepairScrapRepository materialRepairScrapRepository)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
            _materialRepairScrapRepository=materialRepairScrapRepository;
        }

    
        
       
        public async Task<CommandResult> GetGoodsReplacementList(int approvalOfficerId, string adminOfficerId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var Result = await connection.QueryAsync<dynamic>(SqlConstants.MaterialReplacement.SP_MaterialReplacementApproval,
                   new
                   {
                       mode = "replacementApprovalList",
                       approvalOfficerId,
                       adminOfficerId
                   }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(Result.ToList());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
        public async Task<CommandResult> ApproveRejectReplacementRequest(List<MaterialReplacementModel> materials)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                await connection.OpenAsync();
                using (var transaction = await connection.BeginTransactionAsync())
                  {
                    try
                    {
                        if (materials.Any(x => x.StatusId == 19))
                            await SaveMaterialScrapItems(materials);

                        //reassigning material items for received items
                        var receivedRejectedMaterials = materials.Where(x => x.StatusId == 4 || x.StatusId == 3).ToList();

                        foreach (var item in receivedRejectedMaterials)
                        {
                            var param = new DynamicParameters();
                            param.Add("RequisitionId", item.RequisitionId);
                            param.Add("CategoryId", item.CategoryId);
                            param.Add("SubCategoryId", item.SubCategoryId);
                            param.Add("ItemId", item.ItemId);
                            param.Add("BranchId", item.BranchId);
                            param.Add("StatusId", item.StatusId);
                            param.Add("Quantity", item.Quantity);
                            param.Add("Id", item.Id);
                            param.Add("mode", "adminApprovalRequest");
                            param.Add("DocketGcNumber", item.DocketGcNumber);
                            param.Add("AssetCode", item.AssetCode);
                            param.Add("ModifiedBy", item.ModifiedBy);

                            await connection.ExecuteAsync(SqlConstants.MaterialReplacement.SP_MaterialReplacementApproval, param, commandType: System.Data.CommandType.StoredProcedure, transaction: transaction);
                        }

                        await UpdateMaterialReplacementStatus(materials);

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _log.LogException(ex);
                        return CommandResult.Fail(ex.Message);
                    }
                }
                return CommandResult.Success;
            }
        }

        public async Task SaveMaterialScrapItems(List<MaterialReplacementModel> materials)
        {
            try
            {
                //filtering items for scrapped status
                var scrapMaster = materials.Where(x => x.StatusId == 19)
                                          .Select(x => new MaterialRepairScrapAggregate()
                                          {
                                              BranchId = x.BranchId,
                                              RequisitionId = x.RequisitionId,
                                              RequisitionNumber = x.RequisitionNumber,
                                              FinancialYear = x.FinancialYear,
                                              CreatedBy = x.CreatedBy,
                                              Items = new List<MaterialRepairScrapItemAggregate>(),
                                              StatusId = 19 //SEND TO SCRAP FROM REQUISITION REPLACEMENT FLOW
                                          }).FirstOrDefault();

                scrapMaster.Items = materials.Where(x => x.StatusId == 19)
                                          .Select(x => new MaterialRepairScrapItemAggregate()
                                          {
                                              CategoryId = x.CategoryId,
                                              SubCategoryId = x.SubCategoryId,
                                              ItemId = x.ItemId,
                                              Quantity = x.Quantity,
                                              AssetCode = x.AssetCode,
                                              UniqueAssetCode = x.UniqueAssetCode,
                                              CreatedBy = x.CreatedBy,
                                              IsRequestFromReplacement = true,
                                              MaterialReplacementRequestId = x.Id,
                                              RequisitionId = x.RequisitionId,
                                              StatusId = 19 //SEND TO SCRAP FROM REQUISITION REPLACEMENT FLOW
                                          }).ToList();

                await _materialRepairScrapRepository.SaveMaterialRepairScrap(scrapMaster);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateMaterialReplacementStatus(List<MaterialReplacementModel> materials)
        {
            int totalRecordsCount, scrappedCount, receivedCount = 0, rejectedCount = 0, requisitionId = 0, branchId = 0;
            string docketGcNumber = string.Empty;

            totalRecordsCount = materials.Count;
            scrappedCount = materials.Where(x => x.StatusId == 19).Count();
            receivedCount = materials.Where(x => x.StatusId == 4).Count();
            rejectedCount = materials.Where(x => x.StatusId == 3).Count();
            requisitionId = materials.Select(x => x.RequisitionId).FirstOrDefault();
            branchId = materials.Select(x => x.BranchId).FirstOrDefault();
            docketGcNumber = materials.Select(x => x.DocketGcNumber).FirstOrDefault();

            using (var connection = _dbConnectionString.GetConnection())
            {
                connection.Open();
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        await connection.ExecuteAsync(SqlConstants.MaterialReplacement.SP_UpdateMaterialScrapStatus,
                            new
                            {
                                TotalRecordsCount = totalRecordsCount,
                                ScrappedCount = scrappedCount,
                                ReceivedCount = receivedCount,
                                RejectedCount = rejectedCount,
                                RequisitionId = requisitionId,
                                BranchId = branchId,
                                DocketGcNumber = docketGcNumber
                            }, commandType: System.Data.CommandType.StoredProcedure, transaction: transaction);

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
}
