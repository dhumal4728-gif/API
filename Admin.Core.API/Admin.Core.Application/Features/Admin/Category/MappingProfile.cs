using Admin.Core.Application.Models.Admin.Category;
using Admin.Core.Domain.Model.Admin.CategoryRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.Category
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateCategoryModel, CategoryAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateCategoryModel, CategoryAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
