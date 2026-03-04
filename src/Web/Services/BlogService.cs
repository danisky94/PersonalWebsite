using EternalPhoto.Web.Data;
using EternalPhoto.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace EternalPhoto.Web.Services;

public class BlogService(AppDbContext db)
{
    public async Task<List<BlogPost>> GetPublicadosAsync()
        => await db.BlogPosts.Where(b => b.Publicado)
            .OrderByDescending(b => b.PublicadoEm ?? b.CriadoEm)
            .ToListAsync();

    public async Task<List<BlogPost>> GetTodosAsync()
        => await db.BlogPosts.OrderByDescending(b => b.CriadoEm).ToListAsync();

    public async Task<BlogPost?> GetBySlugAsync(string slug)
        => await db.BlogPosts.FirstOrDefaultAsync(b => b.Slug == slug && b.Publicado);

    public async Task<BlogPost?> GetByIdAsync(int id)
        => await db.BlogPosts.FindAsync(id);

    public async Task<BlogPost> CriarAsync(BlogPost post)
    {
        if (post.Publicado && post.PublicadoEm == null)
            post.PublicadoEm = DateTime.UtcNow;
        db.BlogPosts.Add(post);
        await db.SaveChangesAsync();
        return post;
    }

    public async Task AtualizarAsync(BlogPost post)
    {
        if (post.Publicado && post.PublicadoEm == null)
            post.PublicadoEm = DateTime.UtcNow;
        db.BlogPosts.Update(post);
        await db.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var post = await db.BlogPosts.FindAsync(id);
        if (post != null)
        {
            db.BlogPosts.Remove(post);
            await db.SaveChangesAsync();
        }
    }
}
