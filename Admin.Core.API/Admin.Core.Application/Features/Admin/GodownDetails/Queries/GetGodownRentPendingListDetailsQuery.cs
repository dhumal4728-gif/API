using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Dapper;
using MediatR;
using System;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{
    public class GetGodownRentPendingListDetailsQuery : IRequest<CommandResult>
    {
        public int BranchGodownId { get; set; }
    }

    public class GetGodownRentPendingListDetailsHandler : IRequestHandler<GetGodownRentPendingListDetailsQuery, CommandResult>
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ILog _log;

        public GetGodownRentPendingListDetailsHandler(IDbConnectionString dbConnectionString, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetGodownRentPendingListDetailsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                dynamic godownModel = new ExpandoObject();

                using (var connection = _dbConnectionString.GetConnection())
                {
                    var godownRentPendingList = await connection.QueryMultipleAsync(SqlConstants.Godown.SP_BranchGodownDetailMaster, new
                    {
                        mode = "godownRentPendingListDetails",
                        BranchGodownId = request.BranchGodownId
                    }, commandType: CommandType.StoredProcedure);

                    godownModel = godownRentPendingList.Read<dynamic>().FirstOrDefault();

                    if (godownModel != null)
                    {
                        godownModel.OwnerDetails = godownRentPendingList.Read<dynamic>().ToList();
                    }

                    return CommandResult.SuccessWithOutput(godownModel);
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
