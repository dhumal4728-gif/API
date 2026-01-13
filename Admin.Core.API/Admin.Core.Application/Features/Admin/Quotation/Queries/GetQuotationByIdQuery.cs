using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Services;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Admin.QuotationRepository;
using MediatR;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Admin.Core.Application.Features.Admin.Quotation.Queries
{
    public class GetQuotationByIdQuery : IRequest<CommandResult>
    {
        public int Id { get; set; }
    }

    public class GetQuotationByIdHandler : IRequestHandler<GetQuotationByIdQuery, CommandResult>
    {
        private readonly IQuotationRepository _quotationRepository;
        private readonly ILog _log;
        private readonly IConfiguration _configuration;
        private readonly FileService _fileService;
        private readonly string _otherUploadPath;

        public GetQuotationByIdHandler(IQuotationRepository quotationRepository, ILog log, IConfiguration configuration, FileService fileService)
        {
            _quotationRepository = quotationRepository;
            _log = log;
            _otherUploadPath = configuration["ApplicationVariables:OtherFileUploadPath"];
            _fileService = fileService;
        }

        public async Task<CommandResult> Handle(GetQuotationByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _quotationRepository.GetQuotation(request.Id);
                var filepath = result.filePath;
                var id = result.Id.ToString();

                if (!string.IsNullOrEmpty(result.filePath))
                {
                    var folderPath = $"{_otherUploadPath}{"AdminVendorQuotation"}";
                    result.FileList = _fileService.GetFilesFromDirectory(filepath, id, folderPath);                    
                }
                return CommandResult.SuccessWithOutput(result);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
