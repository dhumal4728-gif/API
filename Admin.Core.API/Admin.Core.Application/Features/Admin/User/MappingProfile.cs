using Admin.Core.Application.Models.Admin.User;
using Admin.Core.Domain.Model.Admin.AcessClassRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Admin.User
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateAssignBranchUserModel, UserBranchAssignAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateAssignBranchUserModel, UserBranchAssignAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
