using Admin.Core.Application.Models.Admin.Vendor;
using Admin.Core.Domain.Model.Admin.VendorRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Admin.Vendor
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateVendorModel, VendorAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                     .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<UpdateVendorModel, VendorAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                     .ForMember(x => x.ModifiedOn, opt => opt.Ignore());

            CreateMap<VendorAttachmentModel, VendorAttachmentAggregate>();
            CreateMap<VendorAttachmentAggregate,VendorAttachmentModel>();

        }
    }
}
