using Admin.Core.Application.Models.Transaction.VoucherEntry;
using Admin.Core.Domain.Model.Transaction.VoucherEntryRepository;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Admin.Core.Application.Features.Transaction.VoucherEntry
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateVoucherEntryModel, VoucherEntryAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                       .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
            CreateMap<CreateVoucherEntryDetailsModel, VoucherEntryDetails>();
            CreateMap<CreateVoucherCostTransactionModel, VoucherCostTransaction>();


            CreateMap<UpdateVoucherEntryModel, VoucherEntryAggregate>().ForMember(x => x.CreatedOn, opt => opt.Ignore())
                                                                       .ForMember(x => x.ModifiedOn, opt => opt.Ignore());
            CreateMap<UpdateVoucherEntryDetailsModel, VoucherEntryDetails>();
            CreateMap<UpdateVoucherCostTransactionModel, VoucherCostTransaction>();
        }
    }
}
