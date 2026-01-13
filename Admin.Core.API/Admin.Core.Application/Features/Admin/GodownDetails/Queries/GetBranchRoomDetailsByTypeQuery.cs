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
    public class GetBranchRoomDetailsByTypeQuery : IRequest<CommandResult>
    {
        public int BranchId { get; set; }
        public int RoomTypeId { get; set; }
        public int GodownId { get; set; }
      
    }

    public class GetBranchRoomDetailsByTypeHandler : IRequestHandler<GetBranchRoomDetailsByTypeQuery, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly ILog _log;

        public GetBranchRoomDetailsByTypeHandler(IGodownDetailRepository godownDetailRepository, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _log = log;
        }

        public async Task<CommandResult> Handle(GetBranchRoomDetailsByTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _godownDetailRepository.GetBranchRoomDetailsByType(request.BranchId,request.RoomTypeId,request.GodownId);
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
