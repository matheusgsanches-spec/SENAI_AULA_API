using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SENAI_EXERCICIOS_API_17_06_2026.Models;

namespace SENAI_EXERCICIOS_API_17_06_2026.Controllers
{
      [ApiController]
    [Route("api/[controller]")]
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme>()
        {
            new Filme { Id = 1, Nome = "Vingadores", Genero = "Ação" }
        };

        [HttpGet]
        public IActionResult ListarFilmes()
        {
            return Ok(filmes);
        }

        [HttpPost]
        public IActionResult CadastrarFilme([FromBody] Filme filme)
        {
            filme.Id = filmes.Count + 1;
            filmes.Add(filme);

            return Ok(filme);
        }

        [HttpPut("{id}")]
        public IActionResult EditarFilme(int id, [FromBody] Filme filmeAtualizado)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
                return NotFound("Filme não encontrado.");

            filme.Nome = filmeAtualizado.Nome;
            filme.Genero = filmeAtualizado.Genero;

            return Ok(filme);
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirFilme(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
                return NotFound("Filme não encontrado.");

            filmes.Remove(filme);

            return Ok("Filme excluído com sucesso.");
        }
    }
}