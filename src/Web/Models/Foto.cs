namespace EternalPhoto.Web.Models;

public class Foto
{
    public int Id { get; set; }
    public int GaleriaId { get; set; }
    public Galeria Galeria { get; set; } = null!;
    public string CaminhoFicheiro { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int Ordem { get; set; }
    public int? LarguraOriginal { get; set; }
    public int? AlturaOriginal { get; set; }
}
