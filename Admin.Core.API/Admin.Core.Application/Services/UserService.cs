using Admin.Core.Application.Common.Core;
using Admin.Core.Application.Models.Admin.Menu;
using Admin.Core.Application.Models.Admin.User;
using Admin.Core.Application.Models.Common;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure;
using Admin.Core.Infrastructure.Common;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using AutoMapper;
using Dapper;
using HandlebarsDotNet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using iText.Html2pdf;
using iText.Kernel.Pdf;
using iText.Html2pdf.Resolver.Font;
using iText.Kernel.Geom;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using System.Net.Http;

namespace Admin.Core.Application.Services
{
    public class UserService
    {
        private IEnumerable<UserMenuList> menuDetails { get; set; }
        private readonly IDbConnectionString _dbConnectionString;
        private readonly ISqlServerDataAccess _sqlServerDataAccess;
        private readonly IMapper _mapper;
        private readonly ILog _log;
        private readonly IExecutionContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHttpClientFactory _httpClientFactory;


        public UserService(IHttpClientFactory httpClientFactory,IDbConnectionString dbConnectionString, IHttpContextAccessor httpContextAccessor, ISqlServerDataAccess sqlServerDataAccess,IExecutionContext context, IMapper mapper, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _sqlServerDataAccess = sqlServerDataAccess;
            _mapper = mapper;
            _log = log;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _httpClientFactory = httpClientFactory;


        }

        public async Task<CommandResult> GetBranchAccessByUser(int userId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var userBranchList = await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
                    {
                        LoginId = userId,
                        mode = "branchAccessByUser"
                    }, commandType: System.Data.CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(userBranchList);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> RentClosureList()
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var RentClosureList = await connection.QueryAsync<dynamic>(SqlConstants.RentClosure.SP_AddRentClosure, new
                    { 
                        mode = "RentClosureList"
                    }, commandType: System.Data.CommandType.StoredProcedure);

                    return CommandResult.SuccessWithOutput(RentClosureList);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<dynamic> GetUserAccessByBranch(int branchId)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    return await connection.QueryAsync<dynamic>(SqlConstants.AcessClass.SP_UserLoginBranchAcess, new
                    {
                        BranchId = branchId,
                        mode = "userAccessByBranch"
                    }, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<CommandResult> CheckUserLogin(string userName, string password, bool isSingleSignOn = false)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryAsync<dynamic>(SqlConstants.User.SP_CheckUserLogin, new
                    {
                        userName,
                        password,
                        isSingleSignOn
                    }, commandType: CommandType.StoredProcedure);
                    return CommandResult.SuccessWithOutput(result?.FirstOrDefault());
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetUserSecurityQuestion(string loginId, string dateOfBirth)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dbParams = new DynamicParameters();
                    dbParams.Add("loginId", loginId);
                    dbParams.Add("dateOfBirth", dateOfBirth);
                    dbParams.Add("outputResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    dbParams.Add("mode", EnumHelper.GetEnumDescription(PasswordMode.SecurityQuestion));

                    var result = await connection.QueryAsync(SqlConstants.User.SP_ResetUserPassword, dbParams, commandType: CommandType.StoredProcedure);
                    return result.Count() > 0 ? CommandResult.SuccessWithOutput(result) : CommandResult.Fail("Invalid Login Id Or Date of Birth");
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> ResetPassword(string loginId, string dateOfBirth, int securityQuestionId, string securityAnswer, string password)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dbParams = new DynamicParameters();
                    dbParams.Add("loginId", loginId);
                    dbParams.Add("dateOfBirth", dateOfBirth);
                    dbParams.Add("securityQuestionId", securityQuestionId);
                    dbParams.Add("securityAnswer", securityAnswer);
                    dbParams.Add("password", password);
                    dbParams.Add("outputResult", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    dbParams.Add("mode", EnumHelper.GetEnumDescription(PasswordMode.Reset));

                    await connection.ExecuteAsync(SqlConstants.User.SP_ResetUserPassword, dbParams, commandType: CommandType.StoredProcedure);
                    int result = dbParams.Get<int>("outputResult");

                    return result == 1 ? CommandResult.Success : result == 2
                                       ? CommandResult.Fail("Incorrect Login Id Or Date Of Birth Or Security Answer.")
                                       : CommandResult.Success;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetMenuListByLoginId(string loginId, string appType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var menuDetails = await connection.QueryAsync<MenuDetails>(SqlConstants.Contact.SP_MenuAssign, new { loginId, appType }, commandType: CommandType.StoredProcedure);
                    var menuList = new List<MenuList>();
                    var mainMenu = menuDetails.Where(x => x.MenuFlag == 1).Select(c => new MenuList()
                    {
                        MainMenu = c.Name,
                        MenuType = c.LinkFlag,
                        MenuUrl = c.URL,
                        SubMenu = menuDetails.Where(o => o.MenuFlag == 2 && c.Id == o.MainMenuId && o.IsActive == true).OrderBy(x => x.Sequence).ToList()
                    });

                    //Adding child sub menu for 3rd level menu item
                    mainMenu.ToList().ForEach(parentMenu =>
                    {
                        parentMenu.SubMenu.ForEach(child =>
                        {
                            child.ChildSubMenu = menuDetails.Where(x => x.MenuFlag == 3 && x.MainMenuId == child.Id && child.IsActive == true).OrderBy(x => child.Sequence).ToList();
                        });
                    });
                    return CommandResult.SuccessWithOutput(mainMenu);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> SaveUserActivity(List<UserActivityModel> model)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    foreach (var activityItem in model)
                    {
                        var dynamicParams = new DynamicParameters();
                        dynamicParams.Add("UserId", activityItem.Id);
                        dynamicParams.Add("ActivityType", activityItem.ActivityType);
                        dynamicParams.Add("ActivityTime", activityItem.ActivityTime);
                        dynamicParams.Add("CreatedBy", activityItem.CreatedBy);
                        dynamicParams.Add("CreatedOn", activityItem.CreatedOn);
                        dynamicParams.Add("IsDataSynchronized", activityItem.IsDataSynchronized);
                        dynamicParams.Add("Key", activityItem.Key);
                        dynamicParams.Add("mode", EnumHelper.GetEnumDescription(SqlMode.Insert));

                        await connection.ExecuteAsync(SqlConstants.Contact.SP_UserActivityMaster, dynamicParams, commandType: CommandType.StoredProcedure);
                    }
                    return CommandResult.Success;
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return CommandResult.Fail(ex.Message);
            }
        }

        public async Task<CommandResult> GetRoleWiseMenuDetails(bool isForAdmin, bool isForHR, bool isForDVR)
        {
            using (var connection = _dbConnectionString.GetConnection())
            {
                var menuDetails = //await connection.QueryAsync<MenuDetails>(SqlConstants.Contact.SP_MenuAssign, new { loginId, appType }, commandType: CommandType.StoredProcedure);
                await connection.QueryAsync<MenuDetails>(SqlConstants.Common.SP_GetRoleWiseMenuDetails,
            new
            {
                IsForAdmin = isForAdmin,
                IsForHR = isForHR,
                IsForDVR = isForDVR,
                //RoleIds = _context?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.RoleIds)?.Value,
                AccessClassIds = _context?.User?.Claims?.FirstOrDefault(x => x?.Type == ClaimTypes.AccessClassIds)?.Value,
                // RoleIds = "1",
                //IsVertical = isVerticalMenu
            }, commandType: CommandType.StoredProcedure); ;


                var menuList = new List<MenuList>();
                var mainMenu = menuDetails.Where(x => x.MenuFlag == 1).Select(c => new MenuList()
                {
                    MainMenu = c.Name,
                    MenuType = c.LinkFlag,
                    MenuUrl = c.URL,
                    SubMenu = menuDetails.Where(o => o.MenuFlag == 2 && c.Id == o.MainMenuId && o.IsActive == true).OrderBy(x => x.Sequence).ToList()
                });

                //Adding child sub menu for 3rd level menu item
                mainMenu.ToList().ForEach(parentMenu =>
                {
                    parentMenu.SubMenu.ForEach(child =>
                    {
                        child.ChildSubMenu = menuDetails.Where(x => x.MenuFlag == 3 && x.MainMenuId == child.Id && child.IsActive == true).OrderBy(x => child.Sequence).ToList();
                    });
                });
                return CommandResult.SuccessWithOutput(mainMenu);
            }
           
           // return roleWiseMenuList;
        }
        public void CreateHeirarchicalMenu(UserMenuList menuItem)
        {
            foreach (var subMenuItem in menuItem.SubMenu)
            {
                subMenuItem.SubMenu = menuDetails.Where(x => x.ParentMenuId == subMenuItem.Id).ToList().OrderBy(x => x.Sequence);
                CreateHeirarchicalMenu(subMenuItem);
            }
        }

        public async Task<string> CreateTicketAsync()
        {
  
            var ticketResponse = await CreateTicketAsync("");

            return null;
        }


        private async Task<string> CreateTicketAsync(string toen)
        {
            var ticketRaiseData = new
            {
                id = 0,
                createdBy = "ACPL1817",
                createdOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                modifiedBy = "string",
                modifiedOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                isActive = true,
                financialYear = "2024-25",
                responsiblePerson = "string",
                approvedBy = "string",
                issueResolvedOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                issueRejectedOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                ticketCloseBy = "string",
                ticketCloseOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                ticketReassignBy = "string",
                ticketReassignOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                ticketReopenBy = "string",
                ticketInProgressBy = "string",
                ticketInProgressOn = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
                requestFor = 2,
                customerName = "AMAN JADHAV",
                customerContact = "string",
                customerEmail = "string",
                fromPincode = 0,
                fromStateId = 0,
                fromDistrictId = 0,
                toPincode = 0,
                toStateId = 0,
                toDistrictId = 0,
                locationId = 0,
                bookingDeliveryId = 0,
                priorityId = 1,
                responsibleBranchId = 233,
                applicationId = 3,
                subApplicationId = 164,
                categoryId = 71,
                otherCategory = "string",
                documentNo = "1234",
                sourceOfContact = 3,
                issueDescription = "TEST",
                issueDescriptionBackup = "TEST",
                userTicketAttachment = "string",
                statusId = 1,
                ticketStatusId = 0,
                loginBranchId = 249,
                reassignUserName = "string",
                oldName = "string",
                newName = "string",
                sourceOfContactList = 0,
                ticketResolvePersonName = "string"
            };

            var jsonContent = JsonConvert.SerializeObject(ticketRaiseData);
            var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
           // client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.PostAsync("http://192.168.1.243:2064/api/ticketRaise/addTicketRaise", content);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error calling external API: {errorMessage}");
            }

        }

        public byte[] GeneratePdf()
        {

            var htmlTemplate = @"
            <html>
                <head>
                    <style>
                        table { width: 100%; border-collapse: collapse; }
                        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                        th { background-color: #f2f2f2; }
                    </style>
                </head>
                <body>
                    <h2>Bank Details</h2>
                    <table>
                        <thead>
                            <tr>
                                <th>Account Number</th>
                                <th>Account Holder Name</th>
                                <th>IFSC Code</th>
                                <th>Amount</th>
                                <th>Pan Card No</th>

                            </tr>
                        </thead>
                        <tbody>
                             <tr>
                                <td>5679756434335</td>
                                <td>Nilesh Satre</td>
                                <td>GCDRG5678</td>
                                <td>7500</td>
                                <td>GKDU4545434GDK</td>

                            </tr>
                         </tbody>
                    </table>
                </body>
            </html>";

            var workStream = new MemoryStream();
            try
            {
                ConverterProperties properties = new ConverterProperties();
                properties.SetFontProvider(new DefaultFontProvider(true, true, true));
                //properties.SetMargin(0); // Set margins to zero
                var pdfWriter = new PdfWriter(workStream);
                PdfDocument pdfDoc = new PdfDocument(pdfWriter);
  
                    pdfDoc.SetDefaultPageSize(PageSize.A4);
              
                pdfWriter.SetCloseStream(false);
                 
                HtmlConverter.ConvertToPdf(htmlTemplate, pdfDoc, properties);
             }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
            return workStream.ToArray();
        }
    }
}

