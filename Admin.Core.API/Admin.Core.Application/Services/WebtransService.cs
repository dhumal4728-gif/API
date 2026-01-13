using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Model.Transaction;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Integration;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class WebTransService
    {
        private readonly string _voucherUrl; private readonly string _costCenterUrl; private readonly string _ledgerUrl; private readonly string _costCategoryUrl;
        private readonly string _mainGroupUrl; private readonly string _subGroupUrl; private readonly string _branchUrl; private readonly string _webtransApiKey;
        private readonly string _updateVoucherUrl; private readonly ILog _log; private readonly IConfiguration _configuration;

        public WebTransService(IConfiguration configuration, ILog log)
        {
            _voucherUrl = configuration["ApplicationVariables:CreateVoucherUrl"];
            _costCenterUrl = configuration["ApplicationVariables:CostCenterUrl"];
            _ledgerUrl = configuration["ApplicationVariables:LedgerUrl"];
            _costCategoryUrl = configuration["ApplicationVariables:CostCategoryUrl"];
            _mainGroupUrl = configuration["ApplicationVariables:MainGroupUrl"];
            _subGroupUrl = configuration["ApplicationVariables:SubGroupUrl"];
            _branchUrl = configuration["ApplicationVariables:BranchUrl"];
            _webtransApiKey = configuration["ApplicationVariables:WebTransAccessKey"];
            _updateVoucherUrl = configuration["ApplicationVariables:UpdateVoucherUrl"];
            _log = log;
        }

        public async Task<CommandResult> SaveVoucherDetails(WebtransVoucherModel model, SqlMode mode)
        {
            try
            {
                var webTransUrl = string.Empty;
                if (mode == SqlMode.Insert)
                {
                    if (model.Voucher.SeriesId != "0")
                    {
                        webTransUrl = _updateVoucherUrl;
                    }
                    else
                    {
                        webTransUrl = _voucherUrl;
                    }
                }
                else
                {
                    if (mode == SqlMode.Update && model.Voucher.SeriesId == "0")
                        webTransUrl = _voucherUrl;
                    else
                        webTransUrl = _updateVoucherUrl;
                }

                model.Voucher.AccessKey = _webtransApiKey;
                var apiResult = await HttpRequestFactory.Post(webTransUrl, model);
                var successErrorModel = apiResult.ContentAsType<WebTransCommandResult>();

                if (apiResult.IsSuccessStatusCode)
                {
                    if (!string.IsNullOrEmpty(successErrorModel.StatusCode) && Convert.ToInt32(successErrorModel.StatusCode) != StatusCodes.Success)
                        return CommandResult.Fail(apiResult.ContentAsString());
                    else
                        return CommandResult.SuccessWithOutput(apiResult.ContentAsString());
                }
                else
                    return CommandResult.Fail(apiResult.ContentAsString());
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetWebTransListByType<T>(ImportType importType)
        {
            //List<T> entityModel = new List<T>();
            var entityModel = new WebTransViewModel();
            try
            {
                var webTransUrl = string.Empty;
                switch (importType)
                {
                    case ImportType.CostCenter:
                        webTransUrl = _costCenterUrl;
                        break;
                    case ImportType.Ledger:
                        webTransUrl = $"{_ledgerUrl}{_webtransApiKey}";
                        break;
                    case ImportType.CostCategory:
                        webTransUrl = _costCategoryUrl;
                        break;
                    case ImportType.MainGroup:
                        webTransUrl = _mainGroupUrl;
                        break;
                    case ImportType.SubGroup:
                        webTransUrl = _subGroupUrl;
                        break;
                    case ImportType.BranchMaster:
                        webTransUrl = _branchUrl;
                        break;
                    default:
                        webTransUrl = string.Empty;
                        break;
                }
                var apiResult = await HttpRequestFactory.Get(webTransUrl);
                var successErrorModel = apiResult.ContentAsType<WebTransCommandResult>();
                if (apiResult.IsSuccessStatusCode)
                {
                    if (!string.IsNullOrEmpty(successErrorModel.StatusCode) && Convert.ToInt32(successErrorModel.StatusCode) != StatusCodes.Success)
                        return CommandResult.Fail(apiResult.ContentAsString());
                    else
                    {
                        //var costCenterModel = new List<WebTransCostCenterModel>();
                        //successErrorModel.dataOutPacket.ForEach(x =>
                        //{                            
                        //    costCenterModel = JsonConvert.DeserializeObject<List<WebTransCostCenterModel>>(x);
                        //}); 
                        if (importType == ImportType.BranchMaster)
                        {
                            successErrorModel.dataOutPacket.ForEach(x =>
                            {
                                //entityModel = JsonConvert.DeserializeObject<List<T>>(x);
                                entityModel.Branches = JsonConvert.DeserializeObject<List<WebTransBranchModel>>(x);
                            });
                        }
                        else
                        {
                            successErrorModel.dataOutPacket.ForEach(x =>
                            {
                            //entityModel = JsonConvert.DeserializeObject<List<T>>(x);
                            entityModel = JsonConvert.DeserializeObject<T>(x);
                            });
                        }

                        //return CommandResult.SuccessWithOutput(ExtensionMethods.ToDataTable(entityModel));
                        return CommandResult.SuccessWithOutput(entityModel);
                    }
                }
                else
                    return CommandResult.Fail(apiResult.ContentAsString());
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        /// <summary>
        /// Function used to parse webtrans result 
        /// </summary>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public List<WebtransVoucherModel> GetParsedWebTransResult(string jsonString)
        {
            List<WebtransVoucherModel> webtransResult = new List<WebtransVoucherModel>();

            try
            {
                var successErrorModel = JsonConvert.DeserializeObject<WebTransCommandResult>(jsonString);
                successErrorModel.dataOutPacket.ForEach(x =>
                {
                    x = JsonConvert.DeserializeObject<WebtransVoucherModel>(x);
                    webtransResult.Add(x);
                });
            }
            catch (Exception)
            {
                throw;
            }
            return webtransResult;
        }

        #region Commented Code for Parsing Webtrans api result to specified object
        //var jsonString = apiResult.ContentAsString();
        //var successErrorModel = JsonConvert.DeserializeObject<WebTransCommandResult>(jsonString);
        //List<WebtransVoucherModel> arr = new List<WebtransVoucherModel>();
        //successErrorModel.dataOutPacket.ForEach(x =>
        //{
        //    x = JsonConvert.DeserializeObject<WebtransVoucherModel>(x);
        //    arr.Add(x);
        //});

        //var result = sucessErrorModel.dataOutPacket.Replace(@"\""", @"""");           
        #endregion

        public string SerializeObject(object objectValue)
        {
            try
            {
                return JsonConvert.SerializeObject(objectValue);
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return string.Empty;
        }
    }


    public class ExtensionMethods
    {
        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in Props)
            {
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name);
            }

            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }
    }
}
