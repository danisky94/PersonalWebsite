using EternalPhoto.Web.Data;
using EternalPhoto.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EternalPhoto.Web.Services;

public class ReservaService(AppDbContext db, EmailService emailService)
{
    public async Task<List<Reserva>> GetTodasAsync(EstadoReserva? estado = null)
    {
        var q = db.Reservas.OrderByDescending(r => r.CriadaEm);
        if (estado.HasValue)
            return await q.Where(r => r.Estado == estado.Value).ToListAsync();
        return await q.ToListAsync();
    }

    public async Task<Reserva?> GetByIdAsync(int id)
        => await db.Reservas.FindAsync(id);

    public async Task<Reserva> CriarAsync(Reserva reserva)
    {
        db.Reservas.Add(reserva);
        await db.SaveChangesAsync();
        await emailService.EnviarNotificacaoReservaAsync(reserva);
        return reserva;
    }

    public async Task AtualizarEstadoAsync(int id, EstadoReserva novoEstado, string? notasInternas = null)
    {
        var reserva = await db.Reservas.FindAsync(id);
        if (reserva == null) return;
        reserva.Estado = novoEstado;
        if (notasInternas != null) reserva.NotasInternas = notasInternas;
        await db.SaveChangesAsync();

        if (novoEstado == EstadoReserva.Confirmada)
            await emailService.EnviarConfirmacaoReservaAsync(reserva);
    }
}
