namespace EternalPhoto.Web.Models;

public class Reserva
{
    public int Id { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public string EmailCliente { get; set; } = string.Empty;
    public string? TelefoneCliente { get; set; }
    public string TipoSessao { get; set; } = string.Empty;
    public DateOnly? DataPreferida { get; set; }
    public string? Local { get; set; }
    public string? Mensagem { get; set; }
    public EstadoReserva Estado { get; set; } = EstadoReserva.Pendente;
    public string? NotasInternas { get; set; }
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
}

public enum EstadoReserva
{
    Pendente,
    Confirmada,
    Cancelada,
    Concluida
}
