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
    public class JogoController : ControllerBase
    {
        private static List<Jogo> jogos = new List<Jogo>()
        {
            new Jogo { Id = 1, Nome = "Minecraft", Genero = "Aventura", Preco = 99.90 }
        };

        [HttpGet]
        public IActionResult ListarJogos()
        {
            return Ok(jogos);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarJogoPorId(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
                return NotFound("Jogo não encontrado.");

            return Ok(jogo);
        }

        [HttpPost]
        public IActionResult CadastrarJogo([FromBody] Jogo jogo)
        {
            jogo.Id = jogos.Count + 1;
            jogos.Add(jogo);

            return Ok(jogo);
        }

        [HttpPut("{id}")]
        public IActionResult EditarJogo(int id, [FromBody] Jogo jogoAtualizado)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
                return NotFound("Jogo não encontrado.");

            jogo.Nome = jogoAtualizado.Nome;
            jogo.Genero = jogoAtualizado.Genero;
            jogo.Preco = jogoAtualizado.Preco;

            return Ok(jogo);
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirJogo(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
                return NotFound("Jogo não encontrado.");

            jogos.Remove(jogo);

            return Ok("Jogo excluído com sucesso.");
        }
    }
}