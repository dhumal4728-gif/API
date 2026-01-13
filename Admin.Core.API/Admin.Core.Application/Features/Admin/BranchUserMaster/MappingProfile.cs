using Admin.Core.Application.Models.Admin.BranchUsers;
using Admin.Core.Domain.Model.Admin.BranchRepository;
using Admin.Core.Domain.Model.Admin.BranchUsersRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.BranchUserMaster
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateBranchUserModel, BranchUsersAggregate>()
                .ForMember(x => x.CreatedOn, opt => opt.Ignore())
                .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateBranchUserModel, BranchUsersAggregate>()
             .ForMember(x => x.CreatedOn, opt => opt.Ignore())
             .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
