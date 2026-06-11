using Musicas.WebAPI.BdContextMusica;
using Musicas.WebAPI.Interfaces;
using Musicas.WebAPI.Models;

namespace Musicas.WebAPI.Repositories;

public class MusicaRepository : IMusicaRepository
{
    private readonly MusicaContext _context;

    public MusicaRepository(MusicaContext context)
    {
        _context = context;
    }

    public List<Musica> Listar()
    {
        return _context.Musicas.ToList();
    }

    public Musica? BuscarPorId(Guid id)
    {
        return _context.Musicas.Find(id);
    }

    public Musica Cadastrar(Musica musica)
    {
        _context.Musicas.Add(musica);
        _context.SaveChanges();
        return musica;
    }

    public bool Atualizar(Musica musica)
    {
        _context.Musicas.Update(musica);
        var affected = _context.SaveChanges();
        return affected > 0;
    }

    public bool Deletar(Guid id)
    {
        var musica = _context.Musicas.Find(id);

        if (musica == null)
            return false;

        _context.Musicas.Remove(musica);
        var affected = _context.SaveChanges();
        return affected > 0;
    }
}
