namespace EternalPhoto.Web.Models;

public class BlogPost
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Resumo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public string? ImagemCapaPath { get; set; }
    public bool Publicado { get; set; }
    public bool Destaque { get; set; }
    public string[] Tags { get; set; } = [];
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? PublicadoEm { get; set; }
}
