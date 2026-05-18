using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Kurt.Website;

// ── Configuração SMTP (lida do appsettings.json) ──────
public class SmtpSettings
{
    public string Host     { get; set; } = "smtp.gmail.com";
    public int    Port     { get; set; } = 587;
    public string User     { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    /// <summary>Email que aparece como remetente visível.</summary>
    public string FromName { get; set; } = "K.U.R.T. Website";
    /// <summary>Email onde as mensagens chegam (o teu).</summary>
    public string ToEmail  { get; set; } = string.Empty;
}

// ── Interface ─────────────────────────────────────────
public interface IEmailService
{
    Task SendContactEmailAsync(ContactRequest req, CancellationToken ct = default);
}

// ── Implementação ─────────────────────────────────────
public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtp;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> opts, ILogger<EmailService> logger)
    {
        _smtp   = opts.Value;
        _logger = logger;
    }

    public async Task SendContactEmailAsync(ContactRequest req, CancellationToken ct = default)
    {
        // ── 1. Email para o autor do projeto (notificação) ──
        var notif = BuildNotificationEmail(req);
        await SendAsync(notif, ct);

        // ── 2. Email de confirmação para o utilizador ──────
        var confirm = BuildConfirmationEmail(req);
        await SendAsync(confirm, ct);
    }

    // ─────────────────────────────────────────────────────
    private MimeMessage BuildNotificationEmail(ContactRequest req)
    {
        var newsletterTag = req.Newsletter
            ? "<span style='color:#2d5a27;font-weight:bold'>[NEWSLETTER]</span>"
            : "";

        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(_smtp.FromName, _smtp.User));
        msg.To.Add(MailboxAddress.Parse(_smtp.ToEmail));
        msg.Subject = $"[K.U.R.T.] Nova mensagem de {req.Nome} {(req.Newsletter ? "[newsletter]" : "")}";

        var body = new BodyBuilder
        {
            HtmlBody = $"""
            <div style="font-family:Georgia,serif;max-width:600px;margin:0 auto;
                        background:#0a0a0a;color:#f5f0e8;padding:40px;">
              <h2 style="font-family:'Cinzel',serif;letter-spacing:.15em;
                         color:#f5f0e8;border-bottom:1px solid #2d5a27;
                         padding-bottom:16px;">
                K<span style="color:#2d5a27">.</span>U
                <span style="color:#2d5a27">.</span>R
                <span style="color:#2d5a27">.</span>T
                <span style="color:#2d5a27">.</span>
              </h2>
              <p style="color:#aaa;font-size:12px;letter-spacing:.2em;
                        text-transform:uppercase;margin-top:8px;">
                Nova mensagem recebida {newsletterTag}
              </p>

              <table style="width:100%;margin-top:28px;border-collapse:collapse;">
                <tr>
                  <td style="padding:10px 0;border-bottom:1px solid #1a1a1a;
                              color:#2d5a27;font-size:11px;letter-spacing:.15em;
                              text-transform:uppercase;width:120px;">Nome</td>
                  <td style="padding:10px 0;border-bottom:1px solid #1a1a1a;">{Encode(req.Nome)}</td>
                </tr>
                <tr>
                  <td style="padding:10px 0;border-bottom:1px solid #1a1a1a;
                              color:#2d5a27;font-size:11px;letter-spacing:.15em;
                              text-transform:uppercase;">Email</td>
                  <td style="padding:10px 0;border-bottom:1px solid #1a1a1a;">
                    <a href="mailto:{Encode(req.Email)}" style="color:#f5f0e8;">
                      {Encode(req.Email)}
                    </a>
                  </td>
                </tr>
                <tr>
                  <td style="padding:10px 0;border-bottom:1px solid #1a1a1a;
                              color:#2d5a27;font-size:11px;letter-spacing:.15em;
                              text-transform:uppercase;">Newsletter</td>
                  <td style="padding:10px 0;border-bottom:1px solid #1a1a1a;">
                    {(req.Newsletter ? "✓ Sim" : "Não")}
                  </td>
                </tr>
              </table>

              {(string.IsNullOrWhiteSpace(req.Mensagem) ? "" : $"""
              <div style="margin-top:28px;padding:20px;background:#111;
                          border-left:2px solid #2d5a27;">
                <p style="color:#aaa;font-size:11px;letter-spacing:.15em;
                           text-transform:uppercase;margin-bottom:12px;">Mensagem</p>
                <p style="line-height:1.8;font-style:italic;color:#e8e2d5;">
                  {Encode(req.Mensagem!)}
                </p>
              </div>
              """)}

              <p style="margin-top:40px;font-size:11px;color:#333;text-align:center;
                         font-family:monospace;letter-spacing:.1em;">
                K.U.R.T. — PAP · AE Dona Maria II · Braga · 2025
              </p>
            </div>
            """
        };
        msg.Body = body.ToMessageBody();
        return msg;
    }

    private MimeMessage BuildConfirmationEmail(ContactRequest req)
    {
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(_smtp.FromName, _smtp.User));
        msg.To.Add(MailboxAddress.Parse(req.Email));
        msg.Subject = "K.U.R.T. — Mensagem recebida";

        var newsletterMsg = req.Newsletter
            ? "<p style='color:#2d5a27;'>Será notificado/a assim que o livro estiver disponível.</p>"
            : "";

        var body = new BodyBuilder
        {
            HtmlBody = $"""
            <div style="font-family:Georgia,serif;max-width:600px;margin:0 auto;
                        background:#0a0a0a;color:#f5f0e8;padding:40px;">
              <h2 style="font-family:'Cinzel',serif;letter-spacing:.15em;color:#f5f0e8;">
                K<span style="color:#2d5a27">.</span>U
                <span style="color:#2d5a27">.</span>R
                <span style="color:#2d5a27">.</span>T
                <span style="color:#2d5a27">.</span>
              </h2>

              <p style="margin-top:28px;line-height:1.8;">
                Olá, <strong>{Encode(req.Nome)}</strong>.
              </p>
              <p style="line-height:1.8;color:#c0bdb5;">
                A tua mensagem foi recebida. Obrigado pelo interesse em K.U.R.T.
              </p>
              {newsletterMsg}

              <div style="margin-top:36px;padding:20px;background:#111;
                          border-left:2px solid #2d5a27;font-style:italic;
                          color:#a0a89a;">
                «Nada neste livro é o que parece.»
              </div>

              <p style="margin-top:40px;font-size:11px;color:#333;text-align:center;
                         font-family:monospace;letter-spacing:.1em;">
                K.U.R.T. — PAP · AE Dona Maria II · Braga · 2025
              </p>
            </div>
            """
        };
        msg.Body = body.ToMessageBody();
        return msg;
    }

    private async Task SendAsync(MimeMessage msg, CancellationToken ct)
    {
        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_smtp.Host, _smtp.Port, SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(_smtp.User, _smtp.Password, ct);
            await client.SendAsync(msg, ct);
            _logger.LogInformation("Email enviado para {To}", msg.To);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao enviar email para {To}", msg.To);
            throw;
        }
        finally
        {
            await client.DisconnectAsync(true, ct);
        }
    }

    private static string Encode(string s) =>
        System.Web.HttpUtility.HtmlEncode(s);
}
