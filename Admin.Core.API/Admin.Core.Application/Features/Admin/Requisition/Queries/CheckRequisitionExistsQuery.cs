using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Requisition.Queries
{
    public class CheckRequisitionExistsQuery : IRequest<bool>
    {
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public string CreatedBy { get; set; }
    }

    public class CheckRequisitionExistsHandler : IRequestHandler<CheckRequisitionExistsQuery, bool>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public CheckRequisitionExistsHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<bool> Handle(CheckRequisitionExistsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.ExecuteScalarAsync<bool>(SqlConstants.Requisition.SP_RequisitionMaster, new
                    {
                        mode = "checkRequisitionExists",
                        CategoryId = request.CategoryId,
                        SubCategoryId = request.SubCategoryId,
                        CreatedBy = request.CreatedBy
                    }, commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
