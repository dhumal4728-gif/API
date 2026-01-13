using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Logging;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{
    public class GetGodownOwnerDetailByIdQuery : IRequest<CommandResult>
    {
        public int BranchId { get; set; }
    }

    public class GetGodownOwnerDetailByIdHandler : IRequestHandler<GetGodownOwnerDetailByIdQuery, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly ILog _log;

        public GetGodownOwnerDetailByIdHandler(IGodownDetailRepository godownDetailRepository, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetGodownOwnerDetailByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _godownDetailRepository.GetGodownOwnerDetailsListById(request.BranchId);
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
