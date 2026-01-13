using Admin.Core.Application.Models.Transaction.CaseId;
using Admin.Core.Domain.Model.Transaction.CaseIdRepository;
using AutoMapper;

namespace Admin.Core.Application.Features.Transaction.CaseId
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<UpdateCaseIdModel, CaseIdAggregate>();


        }
    }
}
