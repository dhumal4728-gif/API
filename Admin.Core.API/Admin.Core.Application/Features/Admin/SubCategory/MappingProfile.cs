using Admin.Core.Application.Models.Admin.SubCategory;
using Admin.Core.Domain.Model.Admin.SubCategoryRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.SubCategory
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateSubCategoryModel, SubCategoryAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateSubCategoryModel, SubCategoryAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
