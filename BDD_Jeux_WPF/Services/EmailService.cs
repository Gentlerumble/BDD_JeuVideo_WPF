using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using BDD_Jeux_WPF.Services.Interfaces;

namespace BDD_Jeux_WPF.Services
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly string _expediteurEmail;
        private readonly string _expediteurNom;
        private readonly bool _enableSsl;

        public EmailService()
        {
            _smtpServer = "smtp.gmail.com";
            _smtpPort = 587;
            _smtpUsername = "leoferoge@gmail.com";
            _smtpPassword = "xdsjzfefhcvooelh";
            _expediteurEmail = "leoferoge@gmail.com";
            _expediteurNom = "Collection de Léo";
            _enableSsl = true;
        }

        public EmailService(string smtpServer, int smtpPort, string username, string password,
                           string expediteurEmail, string expediteurNom, bool enableSsl = true)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _smtpUsername = username;
            _smtpPassword = password;
            _expediteurEmail = expediteurEmail;
            _expediteurNom = expediteurNom;
            _enableSsl = enableSsl;
        }

        public bool EstConfigure()
        {
            return !string.IsNullOrWhiteSpace(_smtpServer) &&
                   !string.IsNullOrWhiteSpace(_smtpUsername) &&
                   !string.IsNullOrWhiteSpace(_smtpPassword) &&
                   !string.IsNullOrWhiteSpace(_expediteurEmail);
        }

        public async Task<bool> EnvoyerEmailAsync(string destinataire, string sujet, string corps, bool estHtml = true)
        {
            if (!EstConfigure())
            {
                throw new InvalidOperationException("Le service email n'est pas configuré.  Veuillez configurer les paramètres SMTP.");
            }

            if (string.IsNullOrWhiteSpace(destinataire))
            {
                throw new ArgumentException("L'adresse email du destinataire est requise.", nameof(destinataire));
            }

            try
            {
                using (var client = new SmtpClient(_smtpServer, _smtpPort))
                {
                    client.EnableSsl = _enableSsl;
                    client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    using (var message = new MailMessage())
                    {
                        message.From = new MailAddress(_expediteurEmail, _expediteurNom);
                        message.To.Add(new MailAddress(destinataire));
                        message.Subject = sujet;
                        message.Body = corps;
                        message.IsBodyHtml = estHtml;
                        message.SubjectEncoding = Encoding.UTF8;
                        message.BodyEncoding = Encoding.UTF8;

                        await client.SendMailAsync(message);
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EnvoyerTicketVenteAsync(string destinataire, TicketEmailInfo ticketInfo)
        {
            string sujet = $"Confirmation de votre achat - {ticketInfo.TitreJeu}";
            string corps = GenererCorpsTicketHtml(ticketInfo);

            return await EnvoyerEmailAsync(destinataire, sujet, corps, true);
        }

        private string GenererCorpsTicketHtml(TicketEmailInfo ticket)
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html><head><meta charset='utf-8'></head>");
            sb.AppendLine("<body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>");

            // En-tête
            sb.AppendLine("<div style='background:  linear-gradient(135deg, #4CAF50, #2E7D32); color: white; padding: 20px; text-align: center; border-radius: 10px 10px 0 0;'>");
            sb.AppendLine("<h1 style='margin:  0;'>🎮 Collection de Léo</h1>");
            sb.AppendLine("<p style='margin: 10px 0 0 0;'>Confirmation de votre achat</p>");
            sb.AppendLine("</div>");

            // Corps du ticket
            sb.AppendLine("<div style='background: #f9f9f9; padding: 20px; border:  1px solid #ddd;'>");
            sb.AppendLine($"<h2 style='color: #333; border-bottom: 2px solid #4CAF50; padding-bottom: 10px;'>Ticket N°{ticket.IdVente}</h2>");

            sb.AppendLine("<table style='width: 100%; border-collapse: collapse;'>");
            sb.AppendLine($"<tr><td style='padding: 10px 0; color: #666;'>Date :</td><td style='padding:  10px 0; font-weight: bold;'>{ticket.DateVente:dd/MM/yyyy à HH:mm}</td></tr>");
            sb.AppendLine($"<tr><td style='padding: 10px 0; color: #666;'>Jeu :</td><td style='padding: 10px 0; font-weight: bold;'>{ticket.TitreJeu}</td></tr>");
            sb.AppendLine($"<tr><td style='padding: 10px 0; color: #666;'>Acheteur :</td><td style='padding: 10px 0; font-weight: bold;'>{ticket.PrenomAcheteur} {ticket.NomAcheteur}</td></tr>");
            sb.AppendLine("</table>");

            // Prix
            sb.AppendLine("<div style='background: #4CAF50; color: white; padding: 15px; text-align: center; margin-top: 20px; border-radius: 5px;'>");
            sb.AppendLine($"<span style='font-size: 24px; font-weight: bold;'>Total : {ticket.Prix:N2} €</span>");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");

            // Pied de page
            sb.AppendLine("<div style='background: #333; color: white; padding: 15px; text-align: center; border-radius: 0 0 10px 10px;'>");
            sb.AppendLine("<p style='margin:  0;'>Merci pour votre achat !  🎉</p>");
            sb.AppendLine("<p style='margin: 10px 0 0 0; font-size: 12px; color: #aaa;'>Collection de Léo - Gestion de jeux vidéo</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("</body></html>");

            return sb.ToString();
        }
    }
}
