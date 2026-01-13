using Admin.Core.Application.Common.Core;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using Admin.Core.Infrastructure.Constants;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Category.Queries
{
    public class GetCategoryByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CommandResult>
    {
        private readonly ICategorySubCategoryRepository _categoryRepository;

        public GetCategoryByIdHandler(ICategorySubCategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<CommandResult> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _categoryRepository.Get(request.Id, new CategoryAggregate(), cancellationToken);
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
