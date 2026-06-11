using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Musicas.WebAPI.DTO;
using Musicas.WebAPI.Interfaces;
using Musicas.WebAPI.Models;

namespace Musicas.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MusicaController : ControllerBase
{
    private readonly IMusicaRepository _repository;

    public MusicaController(IMusicaRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<List<Musica>> Listar()
    {
        var musicas = _repository.Listar();
        return Ok(musicas);
    }

    [HttpGet("{id}")]
    public ActionResult<Musica> BuscarPorId(Guid id)
    {
        var musica = _repository.BuscarPorId(id);

        if (musica == null)
            return NotFound();

        return Ok(musica);
    }

    [HttpPost]
    public ActionResult<Musica> Cadastrar(MusicaDTO dto)
    {
        var musica = new Musica
        {
            Nome = dto.Nome,
            Artista = dto.Artista
        };

        _repository.Cadastrar(musica);

        return CreatedAtAction(nameof(BuscarPorId), new { id = musica.IdMusica }, musica);
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, MusicaDTO dto)
    {
        var musica = _repository.BuscarPorId(id);

        if (musica == null)
            return NotFound();

        musica.Nome = dto.Nome;
        musica.Artista = dto.Artista;

        _repository.Atualizar(musica);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Deletar(Guid id)
    {
        var deletado = _repository.Deletar(id);

        if (!deletado)
            return NotFound();

        return NoContent();
    }
}
