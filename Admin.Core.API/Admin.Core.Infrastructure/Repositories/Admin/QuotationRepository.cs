using Admin.Core.Domain.Core;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Infrastructure.Repositories.Admin
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public QuotationRepository(IDbConnectionString dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }

        public async Task<int> AddQuotation(QuotationAggregate quotation)
        {
            int quoteId = 0;
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("VendorId", quotation.VendorId);
                    dynamicParams.Add("VendorQuotationNo", quotation.VendorQuotationNo);
                    dynamicParams.Add("QuotationDate", quotation.QuotationFromDate);
                    dynamicParams.Add("QuotationImagePath", quotation.QuotationImagePath);
                    dynamicParams.Add("SubTotal", quotation.SubTotal);
                    dynamicParams.Add("CGST", quotation.CGST);
                    dynamicParams.Add("SGST", quotation.SGST);
                    dynamicParams.Add("UGST", quotation.UGST);
                    dynamicParams.Add("IGST", quotation.IGST); 
                    dynamicParams.Add("Other", quotation.Other);
                    dynamicParams.Add("TotalAmount", quotation.TotalAmount);
                    dynamicParams.Add("QuotationFromDate", quotation.QuotationFromDate);
                    dynamicParams.Add("QuotationToDate", quotation.QuotationToDate);
                    dynamicParams.Add("Remarks", quotation.Remarks);
                    dynamicParams.Add("TermsCondition", quotation.TermsCondition);
                    dynamicParams.Add("CreatedBy", quotation.CreatedBy);
                    dynamicParams.Add("FinancialYear", quotation.FinancialYear);
                    dynamicParams.Add("RefQuoteNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);
                    dynamicParams.Add("QuoteId", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync(SqlConstants.Quotation.SP_AddQuotation, dynamicParams, commandType: CommandType.StoredProcedure);

                    var refQuoteNumber = dynamicParams.Get<string>("RefQuoteNumber");
                    quoteId = dynamicParams.Get<int>("QuoteId");

                    if (!string.IsNullOrEmpty(refQuoteNumber) && quoteId != 0)
                    {
                        foreach (var quotationItem in quotation.QuotationItems)
                        {
                            var quotationItemParams = new DynamicParameters();
                            quotationItemParams.Add("QuotationId", quoteId);
                            quotationItemParams.Add("QuotationNumber", refQuoteNumber);
                            quotationItemParams.Add("CategoryId", quotationItem.CategoryId);
                            quotationItemParams.Add("SubCategoryId", quotationItem.SubCategoryId);
                            quotationItemParams.Add("ItemId", quotationItem.ItemId);
                            quotationItemParams.Add("HSNCode", quotationItem.HSNCode);
                            quotationItemParams.Add("Quantity", quotationItem.Quantity);
                            quotationItemParams.Add("PerUnitPrice", quotationItem.PerUnitPrice);
                            quotationItemParams.Add("ItemTotal", quotationItem.ItemTotal);
                            quotationItemParams.Add("CGST", quotationItem.CGST);
                            quotationItemParams.Add("SGST", quotationItem.SGST);
                            quotationItemParams.Add("UGST", quotationItem.UGST);
                            quotationItemParams.Add("IGST", quotationItem.IGST);
                            quotationItemParams.Add("CreatedBy", quotationItem.CreatedBy);
                            quotationItemParams.Add("mode", nameof(SqlMode.Insert));

                            await connection.ExecuteAsync(SqlConstants.Quotation.SP_AddQuotationItems, quotationItemParams, commandType: CommandType.StoredProcedure);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return quoteId;
        }

        public async Task RemoveQuotation(int id)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    await connection.ExecuteAsync(SqlConstants.Quotation.SP_QuotationMaster, new { mode = nameof(SqlMode.Delete), Id = id }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> GetQuotation(int id)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                dynamic quotationModel = new ExpandoObject();

                var quotation = await connection.QueryMultipleAsync(SqlConstants.Quotation.SP_QuotationMaster,
                    new
                    {
                        mode = nameof(SqlMode.Select),
                        Id = id
                    }, commandType: CommandType.StoredProcedure);

                quotationModel = quotation.ReadFirstOrDefault<dynamic>();
                if (quotationModel != null)
                {
                    quotationModel.QuotationItems = quotation.Read<dynamic>().ToList();
                }
                return quotationModel;
            }
        }

        public async Task<IEnumerable<dynamic>> GetAllQuotation(string financialYear)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var result = await connection.QueryAsync<dynamic>(SqlConstants.Quotation.SP_QuotationMaster, new
                {
                    mode = nameof(SqlMode.All),
                    FinancialYear = financialYear
                }, commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task UpdateQuotation(QuotationAggregate quotation)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    //dynamicParams.Add("VendorId", quotation.VendorId);
                    //dynamicParams.Add("QuotationDate", quotation.QuotationDate);
                    //dynamicParams.Add("SubTotal", quotation.SubTotal);
                    //dynamicParams.Add("CGST", quotation.CGST);
                    //dynamicParams.Add("SGST", quotation.SGST);
                    //dynamicParams.Add("UGST", quotation.UGST);
                    //dynamicParams.Add("Other", quotation.Other);
                    //dynamicParams.Add("TotalAmount", quotation.TotalAmount);
                    dynamicParams.Add("ModifiedBy", quotation.ModifiedBy);
                    dynamicParams.Add("Id", quotation.Id);
                    dynamicParams.Add("QuotationFromDate", quotation.QuotationFromDate);
                    dynamicParams.Add("QuotationToDate", quotation.QuotationToDate);
                    dynamicParams.Add("Remarks", quotation.Remarks);
                    dynamicParams.Add("TermsCondition", quotation.TermsCondition);
                    dynamicParams.Add("QuotationImagePath", quotation.QuotationImagePath);                    
                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Quotation.SP_QuotationMaster, dynamicParams, commandType: CommandType.StoredProcedure);

                    //CODE COMMENTED BECAUSE QUOTATION ITEMS WILL NOT BE UPDATED ONCE QUOTATION IS SAVED
                    //foreach (var quotationItem in quotation.QuotationItems)
                    //{
                    //    var quotationItemParams = new DynamicParameters();
                    //    quotationItemParams.Add("QuotationId", quotation.Id);
                    //    quotationItemParams.Add("QuotationNumber", quotation.QuotationNumber);
                    //    quotationItemParams.Add("CategoryId", quotationItem.CategoryId);
                    //    quotationItemParams.Add("SubCategoryId", quotationItem.SubCategoryId);
                    //    quotationItemParams.Add("ItemId", quotationItem.ItemId);
                    //    quotationItemParams.Add("Quantity", quotationItem.Quantity);
                    //    quotationItemParams.Add("PerUnitPrice", quotationItem.PerUnitPrice);
                    //    quotationItemParams.Add("ItemTotal", quotationItem.ItemTotal);
                    //    quotationItemParams.Add("CGST", quotationItem.CGST);
                    //    quotationItemParams.Add("SGST", quotationItem.SGST);
                    //    quotationItemParams.Add("UGST", quotationItem.UGST);
                    //    quotationItemParams.Add("CreatedBy", quotationItem.CreatedBy);
                    //    quotationItemParams.Add("ModifiedBy", quotationItem.ModifiedBy);
                    //    quotationItemParams.Add("mode", nameof(SqlMode.Insert));
                    //    connection.Execute(SqlConstants.Quotation.SP_AddQuotationItems, quotationItemParams, commandType: CommandType.StoredProcedure);
                    //}
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<dynamic> PagingQuotation(Pagination pagination)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                     
                    var quotation = await connection.QueryMultipleAsync(SqlConstants.Quotation.SP_QuotationMaster,
                                    new
                                    {
                                        FinancialYear = pagination.FinancialYear,
                                        BranchId = pagination.LoginBranchId,
                                        SearchText = pagination.SearchText,
                                        SortDirection = pagination.SortDirection,
                                        SortProperty = pagination.SortProperty,
                                        CurrentPage = pagination.CurrentPage,
                                        PerPage = pagination.PerPage,
                                        Mode = "paging",
                                        CreatedBy = pagination.CreatedBy

                                    }, commandType: CommandType.StoredProcedure);

                   var first= quotation.ReadFirstOrDefault<dynamic>();
                    var total = first.Read();
                    var data = quotation.Read<dynamic>().ToList();

                    return data;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
