using Admin.Core.Application.Models.Admin.Contact;
using Admin.Core.Domain.Model.Admin.ContactRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.Contact
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateContactModel, ContactAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                             .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateContactModel, ContactAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                             .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<EmployeeCategoryModel, EmployeeCategoryAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                         .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
        }
    }
}
