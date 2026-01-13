using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Admin.GodownDetails.Commands;
using Admin.Core.Domain.Logging;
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
    public class AddReplaceGoDownPagingQuery : IRequest<CommandResult>
    {
        public string User {  get; set; }
        public int BranchId { get; set; }
    }

    public class AddReplaceGoDownPagingHandler : IRequestHandler<AddReplaceGoDownPagingQuery, CommandResult>
    {
        private readonly IGodownDetailRepository _godownDetailRepository;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public AddReplaceGoDownPagingHandler(IGodownDetailRepository godownDetailRepository, IMapper mapper, ILog log)
        {
            _godownDetailRepository = godownDetailRepository;
            _mapper = mapper;
            _log = log;
        }

        public async Task<CommandResult> Handle(AddReplaceGoDownPagingQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _godownDetailRepository.AddReplaceGoDownPaging(request.User, request.BranchId);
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
