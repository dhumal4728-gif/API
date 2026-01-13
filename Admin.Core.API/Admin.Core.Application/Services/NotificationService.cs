using Admin.Core.Application.Model.Common;
using Admin.Core.Domain.Logging;
using Admin.Core.Infrastructure.Connection;
using Admin.Core.Infrastructure.Constants;
using Admin.Core.Integration;
using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using static Admin.Core.Application.Services.EmailService;
using static Admin.Core.Infrastructure.Constants.SqlConstants;

namespace Admin.Core.Application.Services
{

    public interface INotificationService
    {
        Task SendNotification(EventType eventType, EmailModel notificationModel);
        Task SendNotificationForIdCard(EventType eventType, List<Attachment> attachments,string contactId,string requisitionNumber);
    }

    public class NotificationService : INotificationService
    {
        private readonly IDbConnectionString _dbConnectionString;
        private readonly EmailService _emailService;
        private readonly ILog _log;


        public NotificationService(IDbConnectionString dbConnectionString, EmailService emailService, ILog log)
        {
            _dbConnectionString = dbConnectionString;
            _emailService = emailService;
            _log = log;
        }

        public async Task SendNotification(EventType eventType, EmailModel notificationModel)
        {
            //try
            //{
            //    var model = new EmailModel();
            //    string mode = string.Empty;
            //    string mailBodyContent = string.Empty;
            //    string mailLetterTemplate, requestType;
            //    mailLetterTemplate = requestType = string.Empty;

            //    var param = new DynamicParameters();

            //    switch (eventType)
            //    {
                    
            //        case EventType.EmployeeIdCard:
            //            param.Add("ContactId", contactId);
            //            param.Add("mode", nameof(EventType.EmployeeIdCard));
            //            param.Add("RequisitionNumber", requisitionNumber);
            //            mailLetterTemplate = "Admin.Core.Application.Templates.IdCardEmailTemplate.html";
            //            requestType = nameof(EventType.EmployeeIdCard);
            //            break;
            //    }

            //    using (var connection = _dbConnectionString.GetConnection())
            //    {
            //        var result = await connection.QueryMultipleAsync(SqlConstants.Common.SP_GetDataForEmailContent, param, commandType: CommandType.StoredProcedure);
            //        model = result.ReadFirstOrDefault<EmailModel>();
            //        if (model != null)
            //        {
            //            model.Orders = (eventType == EventType.DispatchSave || eventType == EventType.DispatchRejected) ? result.Read<OrderRequestModel>().ToList() : null;
            //            model.OrderNumber = eventType == EventType.RequisitionSuccess ? notificationModel.OrderNumber : model.OrderNumber;
            //            model.Year = DateTime.Now.Year;
            //            model.DocketGcNumber = eventType == EventType.DispatchSuccess ? notificationModel.DocketGcNumber : string.Empty;
            //            model.AdminLiveUrl = ConfigurationManager.AppSettings["adminLiveUrl"];
            //            mailBodyContent = _emailService.Render(mailLetterTemplate, model);

            //            var attachments = new List<Attachment>();

            //            if (eventType == EventType.EmployeeIdCard)
            //            {
            //                var documentData = await GetImageFromFTP
            //                    (
            //                    notificationModel.CandidateId != 0 ? notificationModel.CandidateId.ToString() : model.OrderNumber,
            //                    !string.IsNullOrEmpty(notificationModel.FileName) ? notificationModel.FileName : model.FileName,
            //                    !string.IsNullOrEmpty(notificationModel.Location) ? notificationModel.Location : model.Location,
            //                    notificationModel.CurrentServerUrl
            //                    );

            //                if (documentData != null)
            //                {
            //                    attachments.Add(new Attachment(new MemoryStream(documentData), !string.IsNullOrEmpty(notificationModel.FileName) ? notificationModel.FileName : model.FileName));
            //                }
            //            }

            //            await _emailService.SendEmail(new MessageContent()
            //            {
            //                Attachments = attachments,
            //                BodyHtml = mailBodyContent,
            //                Subject = model.Subject,
            //                To = new List<string>
            //            {
            //                model.ToEmailId
            //            },
            //                From = model.FromEmailId,
            //                Cc = !string.IsNullOrEmpty(model.CCEmailId) ? model.CCEmailId.Split(';').ToList() : new List<string>(),
            //                Bcc = !string.IsNullOrEmpty(model.BCCEmailId) ? model.BCCEmailId.Split(';').ToList() : new List<string>(),
            //                IncludeImageInBody = eventType != EventType.VisitingCard && eventType != EventType.EmployeeIdCard ? true : false,
            //                IsDispatchImage = eventType != EventType.VisitingCard && eventType != EventType.EmployeeIdCard ? true : false
            //            });

            //            model.EmailBodyContent = mailBodyContent;

            //            await SaveEmailAcknowledgement(model, requestType);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _log.LogException(ex);
            //}
        }

        public async Task SendNotificationForIdCard(EventType eventType, List<Attachment> attachments, string contactId, string requisitionNumber)
        {
            try
            {
                var model = new EmailModel();
                string mode = string.Empty;
                string mailBodyContent = string.Empty;
                string mailLetterTemplate, requestType;
                mailLetterTemplate = requestType = string.Empty;

                var param = new DynamicParameters();

                switch (eventType)
                { 
                    case EventType.EmployeeIdCard:
                        param.Add("ContactId", contactId);
                        param.Add("mode", nameof(EventType.EmployeeIdCard));
                        param.Add("RequisitionNumber", requisitionNumber);
                        mailLetterTemplate = "Admin.Core.Application.Templates.IdCardEmailTemplate.html";
                        requestType = nameof(EventType.EmployeeIdCard);
                        break;
                }

                using (var connection = _dbConnectionString.GetConnection())
                {
                    var result = await connection.QueryMultipleAsync(SqlConstants.Common.SP_GetDataForEmailContent, param, commandType: CommandType.StoredProcedure);
                    model = result.ReadFirstOrDefault<EmailModel>();
                    if (model != null)
                    { 
                        mailBodyContent = _emailService.Render(mailLetterTemplate, model);
                         
                        await _emailService.SendEmail(new MessageContent()
                        {
                            Attachments = attachments,
                            BodyHtml = mailBodyContent,
                            Subject = model.Subject,
                            To = new List<string>
                        {
                            model.ToEmailId
                        },
                            From = model.FromEmailId,
                            Cc = !string.IsNullOrEmpty(model.CCEmailId) ? model.CCEmailId.Split(';').ToList() : new List<string>(),
                            Bcc = !string.IsNullOrEmpty(model.BCCEmailId) ? model.BCCEmailId.Split(';').ToList() : new List<string>(),
                            IncludeImageInBody = eventType != EventType.VisitingCard && eventType != EventType.EmployeeIdCard ? true : false,
                            IsDispatchImage = eventType != EventType.VisitingCard && eventType != EventType.EmployeeIdCard ? true : false
                        });

                        model.EmailBodyContent = mailBodyContent;

                        await SaveEmailAcknowledgement(model, requestType);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }



        private async Task SaveEmailAcknowledgement(EmailModel model, string requestType)
        {
            try
            {
                using (var connection = _dbConnectionString.GetConnection())
                {
                    var dbParams = new DynamicParameters();
                    dbParams.Add("EmailBodyContent", model.EmailBodyContent);
                    dbParams.Add("EmailAttachmentContent", model.EmailAttachmentContent);
                    dbParams.Add("ToEmailId", model.ToEmailId);
                    dbParams.Add("CCEmailId", model.CCEmailId);
                    dbParams.Add("BCCEmailId", model.BCCEmailId);
                    dbParams.Add("IsEmailSent", true);
                    dbParams.Add("RequestType", requestType);
                    dbParams.Add("RequisitionNumber", model.OrderNumber);
                    dbParams.Add("IsActive", true);
                    dbParams.Add("CreatedBy", "admin");

                    await connection.ExecuteAsync(SqlConstants.Common.SP_AddEmailAknowledgementDetails, dbParams, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
            }
        }

        private async Task<byte[]> GetImageFromFTP(string moduleId, string fileName, string folderName, string serverUrl)
        {
            try
            {
                var url = $"{serverUrl}/api/file/download?moduleId={moduleId}&fileName={fileName}&folderName={folderName}";
                var apiResult = await HttpRequestFactory.Get(url);
                return apiResult.IsSuccessStatusCode ? apiResult.ContentAsType<byte[]>() : null;
            }
            catch (Exception ex)
            {
                _log.LogException(ex);
                return null;
            }
        }
    }
}
