using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{

    public class GetReplaceGodownRoomTypeQuery : IRequest<CommandResult> {
    public int BranchId { get; set; }
    }

    public class GetReplaceGodownRoomTypeHandler : IRequestHandler<GetReplaceGodownRoomTypeQuery, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly ILog _log;

        public GetReplaceGodownRoomTypeHandler(IGodownDetailRepository godownDetailRepository, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetReplaceGodownRoomTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _godownDetailRepository.GetReplaceGodownRoomType( request.BranchId);
                return CommandResult.SuccessWithOutput(model);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
