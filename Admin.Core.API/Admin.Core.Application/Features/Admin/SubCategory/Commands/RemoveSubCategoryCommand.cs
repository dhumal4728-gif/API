using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.SubCategory.Commands
{
    public class RemoveSubCategoryCommand : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class RemoveCategoryHandler : IRequestHandler<RemoveSubCategoryCommand, CommandResult>
    {
        private readonly ICategorySubCategoryRepository _categoryRepository;
        private readonly IExecutionContext _executionContext;

        public RemoveCategoryHandler(ICategorySubCategoryRepository categoryRepository, IExecutionContext executionContext)
        {
            _categoryRepository = categoryRepository;
            _executionContext = executionContext;
        }

        public async Task<CommandResult> Handle(RemoveSubCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _categoryRepository.Remove
                    (request.Id, nameof(ItemRequestType.SubCategory),
                    _executionContext?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.EmployeeCode)?.Value);
                return CommandResult.Success;
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
                throw;
            }
        }
    }
}
