namespace EternalPhoto.Web.Models;

public class Galeria
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public TipoGaleria Tipo { get; set; }
    public int? Ano { get; set; }
    public string? CapaImagemPath { get; set; }
    public bool Publicado { get; set; }
    public int Ordem { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public List<Foto> Fotos { get; set; } = [];
}

public enum TipoGaleria
{
    Retratos,
    Eventos
}
