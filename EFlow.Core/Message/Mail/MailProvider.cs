using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace EFlow.Core
{
    public class MailProvider : IMailProvider
    {
        private readonly IConfiguration configuration;
        private string SMTPServer;
        private string UserName;
        private string Password;
        private int Port = 587;

        public MailProvider(IConfiguration _configuration)
        {
            configuration = _configuration;
            SMTPServer = configuration["MailProvider:SmtpServer"].ToString();
            UserName = configuration["MailProvider:UserName"].ToString();
            Password = configuration["MailProvider:Password"].ToString();

            int port = 0;
            int.TryParse(configuration["MailProvider:Port"].ToString(), out port);
            if (port > 0) Port = port;
        }
        public bool SendMessage(string subject, string message, string[] address)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(UserName);
            foreach (var item in address)
                mail.To.Add(new MailAddress(item));

            mail.Subject = subject;
            mail.IsBodyHtml = true;
            mail.Body = message;
            SmtpClient smtp = new SmtpClient();
            smtp.Port = Port;
            smtp.Host = SMTPServer;
            smtp.Credentials = new System.Net.NetworkCredential(UserName, Password);
            smtp.EnableSsl = false;
            smtp.Send(mail);

            return false;
        }
    }
}
