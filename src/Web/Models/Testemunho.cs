namespace EternalPhoto.Web.Models;

public class Testemunho
{
    public int Id { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
    public int Classificacao { get; set; } = 5;
    public bool Aprovado { get; set; }
    public bool Destaque { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
