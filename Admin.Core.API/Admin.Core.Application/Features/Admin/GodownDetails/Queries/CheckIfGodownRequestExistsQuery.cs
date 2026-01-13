using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.GodownDetails.Commands;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using Admin.Core.Domain.Logging;
using AutoMapper;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{
    public class CheckIfGodownRequestExistsQuery : IRequest<CommandResult>
    {
        public int BranchId { get; set; }
        public int RoomTypeId { get; set; }
        public int ReplacementGodownId { get; set; }

    }
    public class CheckIfGodownRequestExistsHandler : IRequestHandler<CheckIfGodownRequestExistsQuery, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly ILog _log;

        public CheckIfGodownRequestExistsHandler(IGodownDetailRepository godownDetailRepository, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(CheckIfGodownRequestExistsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _godownDetailRepository.CheckIfGodownRequestExists(request.BranchId, request.RoomTypeId, request.ReplacementGodownId);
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
