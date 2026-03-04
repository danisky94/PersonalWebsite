namespace EternalPhoto.Web.Models;

public class PacotePreco
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string[] Inclui { get; set; } = [];
    public decimal Preco { get; set; }
    public bool Destaque { get; set; }
    public int Ordem { get; set; }
}
