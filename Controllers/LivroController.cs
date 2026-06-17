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
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>()
        {
            new Livro { Id = 1, Titulo = "Dom Casmurro", Autor = "Machado de Assis" }
        };

        [HttpGet]
        public IActionResult ListarLivros()
        {
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarLivroPorId(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
                return NotFound("Livro não encontrado.");

            return Ok(livro);
        }

        [HttpPost]
        public IActionResult CadastrarLivro([FromBody] Livro livro)
        {
            livro.Id = livros.Count + 1;
            livros.Add(livro);

            return Ok(livro);
        }

        [HttpPut("{id}")]
        public IActionResult EditarLivro(int id, [FromBody] Livro livroAtualizado)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
                return NotFound("Livro não encontrado.");

            livro.Titulo = livroAtualizado.Titulo;
            livro.Autor = livroAtualizado.Autor;

            return Ok(livro);
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
                return NotFound("Livro não encontrado.");

            livros.Remove(livro);

            return Ok("Livro excluído com sucesso.");
        }
    }
}