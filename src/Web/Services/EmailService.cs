using EternalPhoto.Web.Data;
using EternalPhoto.Web.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace EternalPhoto.Web.Services;

public class EmailService(AppDbContext db, IConfiguration config, ILogger<EmailService> logger)
{
    private async Task<(string Host, int Port, string User, string Pass, bool Ssl, string From)> GetSmtpConfigAsync()
    {
        var cfg = await db.ConfiguracoesSite.FirstOrDefaultAsync();
        return (
            Host: cfg?.SmtpHost ?? config["SMTP_HOST"] ?? "localhost",
            Port: cfg?.SmtpPort ?? 587,
            User: cfg?.SmtpUser ?? config["SMTP_USER"] ?? string.Empty,
            Pass: cfg?.SmtpPass ?? config["SMTP_PASS"] ?? string.Empty,
            Ssl: cfg?.SmtpSsl ?? true,
            From: cfg?.EmailContacto ?? "foto@dsaraiva.pt"
        );
    }

    private async Task EnviarAsync(string para, string assunto, string corpo)
    {
        var smtpCfg = await GetSmtpConfigAsync();
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("EternalPhoto", smtpCfg.From));
        message.To.Add(MailboxAddress.Parse(para));
        message.Subject = assunto;
        message.Body = new TextPart("html") { Text = corpo };

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(smtpCfg.Host, smtpCfg.Port,
                smtpCfg.Ssl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);
            if (!string.IsNullOrEmpty(smtpCfg.User))
                await client.AuthenticateAsync(smtpCfg.User, smtpCfg.Pass);
            await client.SendAsync(message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falha ao enviar email para {Para}", para);
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }

    public async Task EnviarNotificacaoContactoAsync(MensagemContacto msg)
    {
        var cfg = await db.ConfiguracoesSite.FirstOrDefaultAsync();
        var admin = cfg?.EmailContacto ?? "foto@dsaraiva.pt";
        var corpo = $"""
            <h2>Nova mensagem de contacto</h2>
            <p><strong>Nome:</strong> {msg.Nome}</p>
            <p><strong>Email:</strong> {msg.Email}</p>
            <p><strong>Mensagem:</strong><br/>{msg.Mensagem}</p>
            """;
        await EnviarAsync(admin, $"Nova mensagem de {msg.Nome}", corpo);
    }

    public async Task EnviarNotificacaoReservaAsync(Reserva reserva)
    {
        var cfg = await db.ConfiguracoesSite.FirstOrDefaultAsync();
        var admin = cfg?.EmailContacto ?? "foto@dsaraiva.pt";
        var corpo = $"""
            <h2>Nova reserva recebida</h2>
            <p><strong>Cliente:</strong> {reserva.NomeCliente}</p>
            <p><strong>Email:</strong> {reserva.EmailCliente}</p>
            <p><strong>Tipo de sessão:</strong> {reserva.TipoSessao}</p>
            <p><strong>Data preferida:</strong> {reserva.DataPreferida?.ToString("dd/MM/yyyy") ?? "Não especificada"}</p>
            <p><strong>Local:</strong> {reserva.Local ?? "Não especificado"}</p>
            <p><strong>Mensagem:</strong><br/>{reserva.Mensagem}</p>
            """;
        await EnviarAsync(admin, $"Nova reserva de {reserva.NomeCliente}", corpo);
    }

    public async Task EnviarConfirmacaoReservaAsync(Reserva reserva)
    {
        var corpo = $"""
            <h2>Reserva Confirmada!</h2>
            <p>Olá {reserva.NomeCliente},</p>
            <p>A sua reserva foi confirmada. Aguardamos por si!</p>
            <p><strong>Tipo de sessão:</strong> {reserva.TipoSessao}</p>
            <p><strong>Data:</strong> {reserva.DataPreferida?.ToString("dd/MM/yyyy") ?? "A confirmar"}</p>
            <br/>
            <p>Com os melhores cumprimentos,<br/>Danilo Saraiva — EternalPhoto</p>
            """;
        await EnviarAsync(reserva.EmailCliente, "Reserva Confirmada — EternalPhoto", corpo);
    }
}
