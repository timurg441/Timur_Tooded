using System.Net;
using System.Net.Mail;

namespace Timur_Tooded;

public class GmailSaatja : IEmailSaatja
{
    private const string Saatja = "1ame.xyz07@gmail.com";

    // Rakenduse parool võetakse keskkonnamuutujast GMAIL_APP_PASSWORD (mitte koodist)
    private static string RakenduseParool =>
        Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD") ?? "";

    public void Saada(string saaja, string teema, string sisu, string manusFail)
    {
        using var kiri = new MailMessage(Saatja, saaja, teema, sisu);
        kiri.Attachments.Add(new Attachment(manusFail));

        using var smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(Saatja, RakenduseParool),
            EnableSsl = true
        };
        smtp.Send(kiri);
    }
}
