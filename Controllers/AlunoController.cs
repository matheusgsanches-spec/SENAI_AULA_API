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
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno { Id = 1, Nome = "Sanches", Idade = 15 },
            new Aluno { Id = 2, Nome = "Pedro", Idade = 16 }
        };

        [HttpGet("{id}")]
        public IActionResult BuscarAlunoPorId(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound("Aluno não encontrado.");

            return Ok(aluno);
        }

        [HttpPost]
        public IActionResult CadastrarAluno([FromBody] Aluno aluno)
        {
            aluno.Id = alunos.Count + 1;
            alunos.Add(aluno);

            return Ok(aluno);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarAluno(int id, [FromBody] Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound("Aluno não encontrado.");

            aluno.Nome = alunoAtualizado.Nome;
            aluno.Idade = alunoAtualizado.Idade;

            return Ok(aluno);
        }

        [HttpDelete("{id}")]
        public IActionResult RemoverAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
                return NotFound("Aluno não encontrado.");

            alunos.Remove(aluno);

            return Ok("Aluno removido com sucesso.");
        }
    }
}