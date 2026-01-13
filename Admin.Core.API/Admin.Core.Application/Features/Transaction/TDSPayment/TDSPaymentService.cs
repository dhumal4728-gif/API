using AutoMapper;
using Dapper;
using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Features.Transaction.AccountEffect;
using Admin.Core.Application.Features.Transaction.BillPayment;
using Admin.Core.Application.Features.Transaction.VoucherEntry;
using Admin.Core.Application.Model.Transaction;
using Admin.Core.Domain.Logging;
using Admin.Core.Domain.Model.Transaction.BillPaymentRepository;
//using Admin.Core.Domain.Model.Transaction.TDSPaymentRepository;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Admin.Core.Infrastructure.Constants.SqlConstants;
using System.Dynamic;
using Admin.Core.Application.Models.Transaction.TDSPayment;
using Admin.Core.Domain.Model.Transaction.TDSRepository;
using Admin.Core.Application.Models.Transaction.AccountEffect;

namespace Admin.Core.Application.Features.Transaction.TDSPayment
{
    public class TDSPaymentService : ITDSPaymentService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ITDSPaymentRepository _tdsPaymentRepository;
        private readonly IAccountEffectService _accountEffectService;
        private readonly IMapper _mapper;
        private readonly ILog _log;

        public TDSPaymentService(IDbConnectionString dbConnectionString, ILog log, IMapper mapper
             ,ITDSPaymentRepository tdsPaymentRepository, 
            IAccountEffectService accountEffectService
            //IVoucherEntryService voucherEntryService
            )
        {
            _dbConnectionString = dbConnectionString;
            _log = log;
            _mapper = mapper;
             _tdsPaymentRepository = tdsPaymentRepository;
             _accountEffectService = accountEffectService;
        }

        public async Task<CommandResult> GetTDSPaymentDetails(string billBookingNo)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.Transaction.SP_TDSPaymentMaster, new { mode = "getTDSPaymentDetails", BillBookingNo = billBookingNo }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> AddTDSPayment(TDSPaymentModel tdsPayment)
        {
            try
            {
                var model = _mapper.Map<TDSPaymentAggregate>(tdsPayment);
                var tdsPaymentId = await _tdsPaymentRepository.AddTDSPayment(model);
                var result = await _accountEffectService.PushDataToWebtransAndAccountEffect(tdsPaymentId, SqlMode.Insert, DocumentType.TDSPayment);
                if (result.IsSuccess)
                    return CommandResult.Success;
                else
                    return CommandResult.Fail(result.FailureReason);
            }
            catch (SqlException sqlEx)
            {
                ExceptionHelper.PopulateCustomDataExceptionObject(tdsPayment, ref sqlEx);
                _log.LogDetailedException(sqlEx);
                return CommandResult.Fail(sqlEx.Message);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<dynamic> GetPageTDSPaymentDetailsList(int CurrentPage, int PerPage, string SearchText)
        {
            try
            {
               
                using (var connection = _dbConnectionString.GetConnection())
                {
                    dynamic Model = new ExpandoObject();

                    var tdsPayment = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_TDSPaymentMaster,
                                    new
                                    {
                                        mode = "paging",
                                        CurrentPage = CurrentPage,
                                        PerPage = PerPage,
                                        SearchText = SearchText
                                    }, commandType: CommandType.StoredProcedure);

                    Model.meta = tdsPayment.ReadFirstOrDefault<dynamic>();

                    Model.data = tdsPayment.Read<dynamic>().ToList();

                    return Model;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }



        //    public async Task<CommandResult> GetTDSPaymentSelectedList(int tdsId)
        //    {
        //        dynamic billPaymentList = null;
        //;
        //        try
        //        {
        //            using (var connection = _dbConnectionString.GetAdminConnection())
        //            {
        //                var billPaymentresult = await connection.QueryMultipleAsync(SqlConstants.Transaction.SP_TDSPaymentMaster,
        //                    new
        //                    {
        //                        mode = "select",
        //                        Id = tdsId
        //                    }, commandType: CommandType.StoredProcedure);
        //                billPaymentList = billPaymentresult.ReadFirstOrDefault<dynamic>();

        //                return CommandResult.SuccessWithOutput(billPaymentList);
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            _log.LogException(ex);
        //            return CommandResult.Fail(ex.Message);
        //        }
        //    }
    }
}
