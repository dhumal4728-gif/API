using HandlebarsDotNet;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace Admin.Core.Application.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Render(string templateKey, object model)
        {
            var assembly = GetType().Assembly;
            string mainContent = string.Empty;
            var resource = assembly.GetManifestResourceStream(templateKey);
            using (TextReader reader = new StreamReader(resource))
            {
                mainContent = reader.ReadToEnd();
            }

            var template = Handlebars.Compile(mainContent);

            string result = template(new
            {
                Model = model
            });
            return result;
        }

        public class MessageContent
        {
            public string Subject { get; set; }
            public List<string> To { get; set; }
            public string From { get; set; }
            public string FromDisplay { get; set; }
            public List<string> Cc { get; set; }
            public List<string> Bcc { get; set; }
            public string ReplyTo { get; set; }
            public string BodyHtml { get; set; }
            public bool IncludeImageInBody { get; set; }
            public bool IsRequisitionImage { get; set; }
            public bool IsDispatchImage { get; set; }
            public bool IsBirthdayImage { get; set; }
            public List<Attachment> Attachments { get; set; }

            public MessageContent()
            {
                Cc = new List<string>();
                To = new List<string>();
                Bcc = new List<string>();
                Attachments = new List<Attachment>();
            }
        }

        public async Task SendEmail(MessageContent content)
        {
            var message = new MailMessage();
            content.To.ForEach(x =>
            {
                if (!string.IsNullOrEmpty(x))
                {
                    message.To.Add(new MailAddress(x));
                }
            });

            content.Cc.ForEach(x =>
            {
                if (!string.IsNullOrEmpty(x))
                {
                    message.CC.Add(new MailAddress(x));
                }
            });

            content.Bcc.ForEach(x =>
            {
                if (!string.IsNullOrEmpty(x))
                {
                    message.Bcc.Add(new MailAddress(x));
                }
            });

            if (content.IncludeImageInBody)
            {
                EmbedImageInEmailBody(ref content, ref message, "Admin.Application.Templates.ACPLLogo.png", "ACPLLogo");
            }

            if (content.IsDispatchImage)
            {
                EmbedImageInEmailBody(ref content, ref message, "Admin.Application.Templates.Dispatch-Request.png", "RequisitionAccept");
            }
            else if (content.IsRequisitionImage)
            {
                EmbedImageInEmailBody(ref content, ref message, "Admin.Application.Templates.Requisition-Accept.png", "RequisitionAccept");
            }


            message.From = new MailAddress("no-reply@acplcargo.com");
            message.Subject = content.Subject;
            message.Body = content.BodyHtml;
            message.IsBodyHtml = true;
            message.Priority = MailPriority.High;

            if (content.Attachments.Count > 0)
            {
                content.Attachments.ForEach(attachment =>
                {
                    message.Attachments.Add(attachment);
                });
            }

            var passwordBytes = Convert.FromBase64String(_configuration["ApplicationVariables:EmailPassword"]);
            string emailPassword = Encoding.UTF8.GetString(passwordBytes);

            using (var smtp = new SmtpClient())
            {
                var credential = new NetworkCredential { UserName = "emailapikey", Password = "PHtE6r1cFODjiTN69BJUs6SxQ5WnN40tqbtjf1QVtIdCWKdSFk1UoogtmmPkohcjVKNGRv6Zz4lu4uuZsb7UJ2blMzlLXmqyqK3sx/VYSPOZsbq6x00etlgdcUTdUoHsd9Jo1C3fv9vTNA==" };
                smtp.Credentials = credential;
                smtp.Host = "smtp.zeptomail.in";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                await smtp.SendMailAsync(message);
            }
        }

        private void EmbedImageInEmailBody(ref MessageContent content, ref MailMessage message, string resourceName, string contentId)
        {
            var assembly = GetType().Assembly;

            AlternateView view = AlternateView.CreateAlternateViewFromString(content.BodyHtml, Encoding.UTF8, MediaTypeNames.Text.Html);
            LinkedResource resource = null;
            resource = new LinkedResource(assembly.GetManifestResourceStream(resourceName), MediaTypeNames.Image.Jpeg)
            {
                ContentId = contentId
            };
            view.LinkedResources.Add(resource);
            message.AlternateViews.Add(view);
        }
    }
}
