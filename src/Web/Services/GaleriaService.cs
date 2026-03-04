using EternalPhoto.Web.Data;
using EternalPhoto.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EternalPhoto.Web.Services;

public class GaleriaService(AppDbContext db)
{
    public async Task<List<Galeria>> GetPublicadasAsync(TipoGaleria? tipo = null)
    {
        var q = db.Galerias.Where(g => g.Publicado).OrderBy(g => g.Ordem).ThenByDescending(g => g.Ano);
        if (tipo.HasValue)
            q = q.Where(g => g.Tipo == tipo.Value).OrderBy(g => g.Ordem).ThenByDescending(g => g.Ano);
        return await q.ToListAsync();
    }

    public async Task<List<Galeria>> GetTodasAsync()
        => await db.Galerias.OrderBy(g => g.Ordem).ThenByDescending(g => g.Ano).ToListAsync();

    public async Task<Galeria?> GetBySlugAsync(string slug)
        => await db.Galerias.Include(g => g.Fotos.OrderBy(f => f.Ordem))
            .FirstOrDefaultAsync(g => g.Slug == slug);

    public async Task<Galeria?> GetByIdAsync(int id)
        => await db.Galerias.Include(g => g.Fotos.OrderBy(f => f.Ordem))
            .FirstOrDefaultAsync(g => g.Id == id);

    public async Task<Galeria> CriarAsync(Galeria galeria)
    {
        db.Galerias.Add(galeria);
        await db.SaveChangesAsync();
        return galeria;
    }

    public async Task AtualizarAsync(Galeria galeria)
    {
        db.Galerias.Update(galeria);
        await db.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var galeria = await db.Galerias.Include(g => g.Fotos).FirstOrDefaultAsync(g => g.Id == id);
        if (galeria != null)
        {
            db.Galerias.Remove(galeria);
            await db.SaveChangesAsync();
        }
    }

    public async Task AdicionarFotoAsync(Foto foto)
    {
        db.Fotos.Add(foto);
        await db.SaveChangesAsync();
    }

    public async Task EliminarFotoAsync(int fotoId)
    {
        var foto = await db.Fotos.FindAsync(fotoId);
        if (foto != null)
        {
            db.Fotos.Remove(foto);
            await db.SaveChangesAsync();
        }
    }

    public async Task ReordenarFotosAsync(List<(int FotoId, int NovaOrdem)> ordens)
    {
        foreach (var (fotoId, novaOrdem) in ordens)
        {
            var foto = await db.Fotos.FindAsync(fotoId);
            if (foto != null) foto.Ordem = novaOrdem;
        }
        await db.SaveChangesAsync();
    }
}
