using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.User;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Infrastructure.Common;
using AutoMapper;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using System;
using System.Linq;
using Admin.Core.Infrastructure.Constants;

namespace Admin.Core.Application.Features.Admin.User.Commands
{
    public class UpdateUserBranchAssignCommand : IRequest<CommandResult>
    {
        public UpdateAssignBranchUserModel Model { get; set; }
    }

    internal class UpdateAssignBranchUserHandler : IRequestHandler<UpdateUserBranchAssignCommand, CommandResult>
    {
        private readonly IUserBranchAssignRepository _repository;
        private readonly IExecutionContext _context;
        private readonly IMapper _mapper;

        public UpdateAssignBranchUserHandler(IUserBranchAssignRepository repository, IExecutionContext context, IMapper mapper)
        {
            _repository = repository;
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(UpdateUserBranchAssignCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<UserBranchAssignAggregate>(request.Model);
                result.ModifiedBy = _context.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _repository.Update(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
