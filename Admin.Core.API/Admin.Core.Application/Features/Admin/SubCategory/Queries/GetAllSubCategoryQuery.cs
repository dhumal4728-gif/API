using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Domain.Model.Admin.SubCategoryRepository;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Category.Queries
{
    public class GetAllSubCategoryQuery : IRequest<CommandResult>
    {
    }

    public class GetAllSubCategoryHandler : IRequestHandler<GetAllSubCategoryQuery, CommandResult>
    {
        private readonly ICategorySubCategoryRepository _categoryRepository;

        public GetAllSubCategoryHandler(ICategorySubCategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CommandResult> Handle(GetAllSubCategoryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _categoryRepository.GetAll(new SubCategoryAggregate(), cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
