using Admin.Core.Domain.Model.Transaction.BillBookingRepository;
using Admin.Core.Domain.Model.Transaction.CaseIdRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using System;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Admin.Core.Infrastructure.Repositories.Transaction
{
    public class CaseIdRepository : ICaseIdRepository
    {
        private readonly IDbConnectionString _dbConnectionString;

        public CaseIdRepository(IDbConnectionString dbConnectionString) => _dbConnectionString = dbConnectionString;

       

 
       


        public async Task<dynamic> GetPagedCaseIdList(string searchText, string sortDirection, string sortProperty, string financialYear, int currentPage, int perPage, int caseIdType, int statusId)//, string search, string sortDir, string sortPro, string financialYear, string createdBy
        {
            try
            {
                dynamic caseIdModel = new ExpandoObject();
                using (var connection = _dbConnectionString.GetConnection())
                {


                    var caseId = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_CaseIdMaster,
                                    new
                                    {

                                        FinancialYear = financialYear,
                                        SearchText = searchText,
                                        SortDirection = sortDirection,
                                        SortProperty = sortProperty,
                                        CurrentPage = currentPage,
                                        PerPage = perPage,
                                        CaseTypeId = caseIdType,
                                        StatusId = statusId,
                                        mode = "paging",

                                    }, commandType: CommandType.StoredProcedure);
                    caseIdModel.meta = caseId.ReadFirstOrDefault<dynamic>();

                    caseIdModel.data = caseId.Read<dynamic>().ToList();
                }
                return caseIdModel;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task UpdateCaseIdDetails(CaseIdAggregate caseId)
        {            
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dynamicParams = new DynamicParameters();
                    dynamicParams.Add("Id", caseId.Id);
                    dynamicParams.Add("StatusId", caseId.StatusId);
                    dynamicParams.Add("Remark", caseId.Remark);
                    dynamicParams.Add("ModifiedBy", caseId.ModifiedBy);
                    dynamicParams.Add("IsAccountEffectPost", caseId.StatusId == 4);
                    dynamicParams.Add("mode", nameof(SqlMode.Update));

                    await connection.ExecuteAsync(SqlConstants.Transaction.SP_CaseIdMaster, dynamicParams, commandType: CommandType.StoredProcedure);                    
                }
               
            }
            catch (Exception)
            {
                throw;
            }
        }



    }
}
