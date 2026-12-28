using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Web.Hosting;
using Golazo.Models;

namespace Golazo.Services
{
    /// <summary>
    /// Sends the booking emails. The mail login comes from AppSecrets.config, which is never committed.
    /// Without a mail login, the emails are saved as files in App_Data/Mail so the app also works on a new computer.
    /// </summary>
    public class BookingMailer
    {
        public void AskTeamToPay(Scheduler booking, ICollection<string> memberEmails)
        {
            if (memberEmails.Count == 0)
            {
                return;
            }

            var price = BookingRules.PricePerMember(memberEmails.Count);
            var from = new MailAddress(Setting("Mail:From"), Setting("Mail:FromName"));

            using (var client = CreateClient())
            {
                foreach (var email in memberEmails)
                {
                    using (var message = new MailMessage(from, new MailAddress(email)))
                    {
                        message.Subject = "Booking";
                        message.Body = $"{booking.TeamName} has booked {booking.GroundName} on {booking.StartTime:yyyy-MM-dd} " +
                            $"from {booking.StartTime:HH\\:mm} to {booking.EndTime:HH\\:mm}.\r\n\r\n" +
                            FormattableString.Invariant($"You have to pay ${price:0.00} for the booking.");
                        client.Send(message);
                    }
                }
            }
        }

        private static SmtpClient CreateClient()
        {
            var user = Setting("Mail:User");
            if (string.IsNullOrEmpty(user))
            {
                var folder = HostingEnvironment.MapPath("~/App_Data/Mail");
                Directory.CreateDirectory(folder);
                return new SmtpClient
                {
                    DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                    PickupDirectoryLocation = folder
                };
            }

            return new SmtpClient(Setting("Mail:Host"), int.Parse(Setting("Mail:Port")))
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(user, Setting("Mail:Password"))
            };
        }

        private static string Setting(string name)
        {
            return ConfigurationManager.AppSettings[name];
        }
    }
}
