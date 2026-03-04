namespace EternalPhoto.Web.Models;

public class ConfiguracaoSite
{
    public int Id { get; set; } = 1;
    public string BioTexto { get; set; } = string.Empty;
    public string BioTextoCompleto { get; set; } = string.Empty;
    public string? FotoPerfilPath { get; set; }
    public string EmailContacto { get; set; } = "foto@dsaraiva.pt";
    public string? SmtpHost { get; set; }
    public int SmtpPort { get; set; } = 587;
    public string? SmtpUser { get; set; }
    public string? SmtpPass { get; set; }
    public bool SmtpSsl { get; set; } = true;
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? BehanceUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public bool MostrarPrecos { get; set; } = true;
    public bool MostrarReservas { get; set; } = true;
    public bool MostrarBlog { get; set; } = true;
}
