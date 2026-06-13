using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Hangfire;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using made_api.Data;

namespace made_api.Services
{
    public interface IEmailService
    {
        Task Send(string to, string toName, string title, string body, bool html = true, List<string> attachmentPaths = null);
        Task SendQueue(string to, string toName, string title, string body, bool html = true, List<string> attachmentPaths = null);
        Task Send(MimeMessage message);
    }

    public class EmailService : IEmailService
    {
        private string smtpServer;
        private int smtpPort;
        private bool secure;
        private string userName;
        private string password;
        public EmailService(IConfiguration config)
        {
            var mailConfig = config.GetSection("EmailConfig");
            smtpServer = mailConfig["SmtpServer"];
            smtpPort = int.Parse(mailConfig["SmtpPort"]);
            secure = bool.Parse(mailConfig["Secure"]);
            userName = mailConfig["UserName"];
            password = mailConfig["Password"];
        }

        public async Task SendQueue(string to, string toName, string title, string body, bool html = true, List<string> attachmentPaths = null)
        {
            try
            {
                var storage = Hangfire.JobStorage.Current;
                // if not throwing error it was initialized, so use hangfire fire and forget
            }
            catch (Exception)
            {
                await Send(to, toName, title, body, html, attachmentPaths);
                return;
            }

            BackgroundJob.Enqueue(() => Send(to, toName, title, body, html, attachmentPaths));

        }
        public async Task Send(string to, string toName, string title, string body, bool html = true, List<string> attachmentPaths = null)
        {
            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress("admin@app", userName));
            msg.To.Add(new MailboxAddress(toName, to));
            msg.Subject = title;

            //     msg.Body = new TextPart(html ? "html" : "plain")
            //     {
            //         Text = body;
            // }
            var builder = new BodyBuilder();
            if (html)
            {
                builder.HtmlBody = body;
            }
            else
            {
                builder.TextBody = body;
            }

            if (attachmentPaths != null)
            {
                foreach (var item in attachmentPaths)
                {
                    builder.Attachments.Add(item);
                }
            }

            msg.Body = builder.ToMessageBody();
            await Send(msg);

        }

        public async Task Send(MimeMessage message)
        {
            if (message == null) throw new Exception("MimeMessage can not null");
            await SendJob(message);
            // try
            // {
            //     var storage = Hangfire.JobStorage.Current;
            //     // if not throwing error it was initialized, so use hangfire fire and forget
            // }
            // catch (Exception)
            // {
            //     await SendJob(message);
            //     return;
            // }

            // BackgroundJob.Enqueue(() => SendJob(message));

        }
        public async Task SendJob(MimeMessage message)
        {
            using (var smtp = new SmtpClient())
            {
                //TODO temporary fix for: An error occurred while attempting to establish an SSL or TLS connection.
                smtp.CheckCertificateRevocation = false;

                // await smtp.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                // await smtp.ConnectAsync(smtpServer, smtpPort, secure, default(CancellationToken));
                await smtp.ConnectAsync(smtpServer, smtpPort, secure ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto, default(CancellationToken));
                await smtp.AuthenticateAsync(userName, password);

                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);
            }
        }
        //public string Html(string htmlBody, bool withFooter = true)
        //{
        //    var sb = new StringBuilder();


        //    sb.AppendLine(@"
        //        <html lang=""en"" xmlns=""https://www.w3.org/1999/xhtml"" xmlns:o=""urn:schemas-microsoft-com:office:office""><head>
        //            <meta charset=""utf-8"">
        //            <meta name=""viewport"" content=""width=device-width,initial-scale=1"">
        //            <meta name=""x-apple-disable-message-reformatting"">
        //            <title></title>
        //            <!--[if mso]>
        //            <style>
        //                table {border-collapse:collapse;border-spacing:0;border:none;margin:0;}
        //                div, td {padding:0;}
        //                div {margin:0 !important;}
        //            </style>
        //            <noscript>
        //                <xml>
        //                    <o:OfficeDocumentSettings>
        //                    <o:PixelsPerInch>96</o:PixelsPerInch>
        //                    </o:OfficeDocumentSettings>
        //                </xml>
        //            </noscript>
        //            <![endif]-->
        //            <style>
        //                table, td, div, h1, p {
        //                    font-family: Arial, sans-serif;
        //                }

        //                h1 {
        //                box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';color:#3d4852;font-size:18px;font-weight:bold;margin-top:0;text-align:left;
        //                text-align:center;
        //                }
        //                p {
        //                    box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';font-size:16px;line-height:1.5em;margin-top:0;text-align:left;
        //                }
        //                table td {
        //                    vertical-align: baseline;
        //                }
        //                a.button {
        //                    box-sizing: border-box;
        //                    font-family: -apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';
        //                    border-radius: 4px;
        //                    color: #fff;
        //                    display: inline-block;
        //                    overflow: hidden;
        //                    text-decoration: none;
        //                    background-color: #2d3748;
        //                    border-bottom: 8px solid #2d3748;
        //                    border-left: 18px solid #2d3748;
        //                    border-right: 18px solid #2d3748;
        //                    border-top: 8px solid #2d3748;
        //                    height:35px;
        //                }
        //                a.button-negative {
        //                    box-sizing: border-box;
        //                    font-family: -apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';
        //                    border-radius: 4px;
        //                    color: #fff;
        //                    display: inline-block;
        //                    overflow: hidden;
        //                    text-decoration: none;
        //                    background-color: #ad5353;
        //                    border-bottom: 8px solid #ad5353;
        //                    border-left: 18px solid #ad5353;
        //                    border-right: 18px solid #ad5353;
        //                    border-top: 8px solid #ad5353;
        //                    height:35px;
        //                }
        //            </style>
        //        </head>
        //        <body style=""margin:0;padding:0;word-spacing:normal;background-color:#939297;"">
        //            <div role=""article"" aria-roledescription=""email"" lang=""en"" style=""text-size-adjust:100%;-webkit-text-size-adjust:100%;-ms-text-size-adjust:100%;background-color:#939297;"">
        //                <table width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';background-color:#edf2f7;margin:0;padding:0;width:100%;"">
        //        <tbody><tr>
        //        <td align=""center"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';"">
        //        <table width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';margin:0;padding:0;width:100%;"">
        //        <tbody>
               
        //        <tr>
        //            <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';padding:25px 0 0 0;text-align:center"">
        //                <a href=""#"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';color:#c8c8c8;font-weight:bold;text-decoration:none;display:inline-block"" target=""_blank"" >
        //                XING PET CARE AND CLINIC
        //                </a>
        //            </td>
        //        </tr>
        //        <tr>
        //            <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';padding:0;text-align:center"">
        //                <span style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';color:#c8c8c8;font-weight:bold;text-decoration:none;display:inline-block"" target=""_blank"" >
        //                Ruko Victoria Hills No 33-K. JL Tole Iskandar RT004/ RW006
        //                <span>
        //            </td>
        //        </tr>
        //        <tr>
        //            <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';padding:0;text-align:center"">
        //                <span style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';color:#c8c8c8;font-weight:bold;text-decoration:none;display:inline-block"" target=""_blank"" >
        //                Pancoranmas, Depok 16436
        //                <span>
        //            </td>
        //        </tr>
        //        <tr>
        //            <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';padding:0;text-align:center"">
        //                <a href=""https://wa.me/6285782481186"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';color:#c8c8c8;font-weight:bold;text-decoration:none;display:inline-block"" target=""_blank"" >
        //                085782481186
        //                <a>
        //            </td>
        //        </tr>
        //        <tr>
        //            <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';padding:0 0 25px 0;text-align:center"">
        //                <a href=""mailto://xingpet@gmail.com"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';color:#c8c8c8;font-weight:bold;text-decoration:none;display:inline-block"" target=""_blank"" >
        //                xingpet@gmail.com
        //                <a>
        //            </td>
        //        </tr>


        //        <tr>
        //        <td width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';background-color:#edf2f7;border-bottom:1px solid #edf2f7;border-top:1px solid #edf2f7;margin:0;padding:0;width:100%"">
        //        <table class=""m_-5150047522908438776inner-body"" align=""center"" width=""570"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';background-color:#ffffff;border-color:#e8e5ef;border-radius:2px;border-width:1px;margin:0 auto;padding:0;width:570px;max-width: 130vw;"">

        //        <tbody><tr>
        //        <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';max-width:100vw;padding:32px"">
        //                    ");

        //    sb.AppendLine(htmlBody);

        //    if (withFooter)
        //    {
        //        sb.AppendLine(@"
        //            <p>Regards,<br>
        //                Xing Pet Care &amp; Clinic</p>
        //        ");

        //        sb.AppendLine(@"
        //            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';border-top:1px solid #e8e5ef;margin-top:25px;padding-top:25px"">
        //                <tbody><tr>
        //                <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol'"">
        //                <p style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';line-height:1.5em;margin-top:0;text-align:left;font-size:14px"">
        //                Immediate contacts:
        //                </p><table>
        //                <tbody>
        //                    <tr>
        //                        <td>Whatsapp</td>
        //                        <td>:</td>
        //                        <td><a href=""https://wa.me/6285782481186"" style=""text-decoration: none; color: #3d6db3"">085782481186</a></td>
        //                    </tr>
        //                    <tr>
        //                        <td>Email</td>
        //                        <td>:</td>
        //                        <td><a href=""mailto://xingpet@gmail.com"" style=""text-decoration: none;color: #3d6db3;"">
        //                            xingpet@gmail.com
        //                        </td>
        //                    </tr>
        //                </tbody></table>
        //                                            </td>
        //                    </tr>
        //                    </tbody></table>
        //        ");

        //    }

        //    sb.AppendLine($@"
        //            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';border-top:1px solid #e8e5ef;margin-top:25px;padding-top:25px"">
        //                <tbody><tr>
        //                <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol'"">
        //                <p style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';line-height:1.5em;margin-top:0;text-align:left;font-size:14px"">
        //                <img src=""https://cdn.pixabay.com/photo/2016/03/31/14/37/check-mark-1292787__480.png"" width:""25"" height=""25""> Saya telah membaca dan menyetujui isi konsen form ini. 
        //                </p>
        //                </td>
        //                    </tr>
        //                    </tbody></table>
        //        ");

        //    sb.AppendLine(@"                

        //                    </td>
        //                    </tr>
        //                    </tbody></table>
        //                    </td>
        //                    </tr>

        //                    <tr>
        //                    <td style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol'"">
        //                    <table class=""m_-5150047522908438776footer"" align=""center"" width=""570"" cellpadding=""0"" cellspacing=""0"" role=""presentation"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';margin:0 auto;padding:0;text-align:center;width:570px"">
        //                    <tbody><tr>
        //                    <td align=""center"" style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';max-width:100vw;padding:32px"">
        //                    <p style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';line-height:1.5em;margin-top:0;color:#b0adc5;font-size:12px;text-align:center"">© 2021 Xing Pet Care &amp; Clinic. All rights reserved.</p>
        //                    <p style=""box-sizing:border-box;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif,'Apple Color Emoji','Segoe UI Emoji','Segoe UI Symbol';line-height:1.5em;margin-top:0;color:#b0adc5;font-size:12px;text-align:center"">Jl. Tole Iskandar No.33, Tirtajaya, Kec. Sukmajaya, Kota Depok,
        //                                    Jawa Barat 16412</p>

        //                    </td>
        //                    </tr>
        //                    </tbody></table>
        //                    </td>
        //                    </tr>
        //                    </tbody></table>
        //                    </td>
        //                    </tr>
        //                    </tbody></table>
        //                        </div>

        //                    </body></html>
        //    ");

        //    return sb.ToString();
        //}
    }
}