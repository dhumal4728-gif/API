using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Infrastructure.Constants;

namespace Admin.Core.Application.Features.Admin.Category.Queries
{
    public class GetAllCategoryQuery : IRequest<CommandResult>
    {
    }

    public class GetAllCategoryHandler : IRequestHandler<GetAllCategoryQuery, CommandResult>
    {
        private readonly ICategorySubCategoryRepository _categoryRepository;

        public GetAllCategoryHandler(ICategorySubCategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CommandResult> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _categoryRepository.GetAll(new CategoryAggregate(), cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
