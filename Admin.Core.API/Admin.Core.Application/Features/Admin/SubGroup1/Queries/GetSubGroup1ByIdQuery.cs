using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.SubGroupRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubGroup1.Queries
{
    public class GetSubGroup1ByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetSubGroupByIdHandler : IRequestHandler<GetSubGroup1ByIdQuery, CommandResult>
    {
        private readonly ISubGroupRepository _subGroupRepository;
        private readonly ILog _log;

        public GetSubGroupByIdHandler(ISubGroupRepository subGroupRepository, ILog log)
        {
            _subGroupRepository = subGroupRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetSubGroup1ByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _subGroupRepository.Get(request.Id, nameof(SubGroup1Aggregate));
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
