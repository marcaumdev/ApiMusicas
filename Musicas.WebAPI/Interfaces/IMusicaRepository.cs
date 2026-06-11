using Musicas.WebAPI.Models;

namespace Musicas.WebAPI.Interfaces;

public interface IMusicaRepository
{
    List<Musica> Listar();
    Musica? BuscarPorId(Guid id);
    Musica Cadastrar(Musica tipoContato);
    bool Atualizar(Musica tipoContato);
    bool Deletar(Guid id);
}
