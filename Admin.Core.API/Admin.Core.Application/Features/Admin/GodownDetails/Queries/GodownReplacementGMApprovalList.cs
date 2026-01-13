using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.GodownDetailRepository;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.GodownDetails.Queries
{
    public class GodownReplacementGMApprovalList : IRequest<CommandResult>
    {
        public string LoginId { get; set; }
     }

    public class GodownReplacementGMApprovalListHandler : IRequestHandler<GodownReplacementGMApprovalList, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly IMapper _mapper;
 
        public GodownReplacementGMApprovalListHandler(IGodownDetailRepository godownDetailRepository, IMapper mapper )
        {
            _godownDetailRepository = godownDetailRepository;
            _mapper = mapper;
         }

        public async Task<CommandResult> Handle(GodownReplacementGMApprovalList request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _godownDetailRepository.GodownReplacementGMApprovalList(request.LoginId);
                return CommandResult.SuccessWithOutput(model);
            }
            catch (Exception ex)
            {
                 return CommandResult.Fail(ex.Message);
            }
        }
    }
}
