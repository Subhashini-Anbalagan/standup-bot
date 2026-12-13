using System.Net;
using System.Net.Mail;
using StandupBot.Models;

namespace StandupBot.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public bool SendEmail(string toEmail, string htmlBody)
        {
            try
            {
                var fromEmail   = _config["EmailSettings:FromEmail"];
                var appPassword = _config["EmailSettings:AppPassword"];

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port                  = 587,
                    Credentials           = new NetworkCredential(
                                               fromEmail, appPassword),
                    EnableSsl             = true,
                    DeliveryMethod        = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                };

                var mail = new MailMessage();
                mail.From = new MailAddress(fromEmail!, "Standup Bot");
                mail.To.Add(toEmail);
                mail.Subject    = $"Daily Standup Report - {DateTime.Today:MMMM dd, yyyy}";
                mail.Body       = htmlBody;
                mail.IsBodyHtml = true;

                smtpClient.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("EMAIL ERROR: " + ex.Message);
                return false;
            }
        }

        public string BuildReportHtml(
            List<Standup> standups,
            List<User> pendingMembers)
        {
            string html = $@"
            <html>
            <body style='font-family: Arial, sans-serif;
                         max-width: 700px;
                         margin: auto;
                         padding: 20px;
                         background-color: #f4f6f9;'>

                <div style='background-color: #1E3A5F;
                            padding: 25px;
                            border-radius: 10px;
                            text-align: center;'>
                    <h1 style='color: white; margin: 0;'>
                        Daily Standup Report
                    </h1>
                    <p style='color: #BDE0F5; margin: 5px 0;'>
                        {DateTime.Today:MMMM dd, yyyy}
                    </p>
                </div>

                <div style='background: white;
                            padding: 15px 25px;
                            margin: 15px 0;
                            border-radius: 8px;'>
                    <span style='color: #27AE60; font-weight: bold;'>
                        Submitted: {standups.Count}
                    </span>
                    &nbsp;&nbsp;
                    <span style='color: #E74C3C; font-weight: bold;'>
                        Pending: {pendingMembers.Count}
                    </span>
                </div>";

            foreach (var s in standups)
            {
                string blockerColor = string.IsNullOrEmpty(s.Blockers)
                    ? "#27AE60" : "#E74C3C";
                string blockerText = string.IsNullOrEmpty(s.Blockers)
                    ? "None" : s.Blockers;

                html += $@"
                <div style='background: white;
                            padding: 20px;
                            margin: 10px 0;
                            border-radius: 8px;
                            border-left: 5px solid #2E86AB;'>
                    <h3 style='color: #1E3A5F; margin: 0 0 12px 0;'>
                        {s.User?.Name}
                    </h3>
                    <p style='margin: 6px 0;'>
                        <b style='color:#27AE60;'>Yesterday:</b>
                        {s.Yesterday}
                    </p>
                    <p style='margin: 6px 0;'>
                        <b style='color:#2E86AB;'>Today:</b>
                        {s.TodayPlan}
                    </p>
                    <p style='margin: 6px 0;'>
                        <b style='color:{blockerColor};'>Blocker:</b>
                        <span style='color:{blockerColor};'>
                            {blockerText}
                        </span>
                    </p>
                </div>";
            }

            if (pendingMembers.Count > 0)
            {
                html += @"
                <div style='background: #FEF9E7;
                            padding: 20px;
                            margin: 10px 0;
                            border-radius: 8px;
                            border-left: 5px solid #F39C12;'>
                    <h3 style='color: #E67E22; margin: 0 0 10px 0;'>
                        Pending Members
                    </h3>";

                foreach (var p in pendingMembers)
                {
                    html += $@"
                    <p style='margin: 4px 0; color: #7F8C8D;'>
                        {p.Name} — not yet submitted
                    </p>";
                }
                html += "</div>";
            }

            html += @"
                <div style='text-align: center;
                            padding: 15px;
                            color: #7F8C8D;
                            font-size: 12px;'>
                    Sent by Remote Team Standup Bot
                </div>
            </body>
            </html>";

            return html;
        }
    }
}