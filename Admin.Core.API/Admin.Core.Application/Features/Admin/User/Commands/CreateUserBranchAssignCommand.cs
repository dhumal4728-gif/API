using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.User;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.User.Commands
{
    public class CreateUserBranchAssignCommand : IRequest<CommandResult>
    {
        public CreateAssignBranchUserModel Model { get; set; }
    }

    internal class CreateAssignBranchUserHandler : IRequestHandler<CreateUserBranchAssignCommand, CommandResult>
    {
        private readonly IUserBranchAssignRepository _repository;
        private readonly IExecutionContext _context;
        private readonly IMapper _mapper;

        public CreateAssignBranchUserHandler(IUserBranchAssignRepository repository, IExecutionContext context, IMapper mapper)
        {
            _repository = repository;
            _context = context;
            _mapper = mapper;
        }

        public async Task<CommandResult> Handle(CreateUserBranchAssignCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = _mapper.Map<UserBranchAssignAggregate>(request.Model);
                result.CreatedBy = _context.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value;
                await _repository.Add(result);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
