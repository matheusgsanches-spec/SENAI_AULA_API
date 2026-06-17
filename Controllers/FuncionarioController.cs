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
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new List<Funcionario>();

        [HttpPost]
        public IActionResult CadastrarFuncionario([FromBody] Funcionario funcionario)
        {
            funcionario.Id = funcionarios.Count + 1;
            funcionarios.Add(funcionario);

            return Ok(funcionario);
        }
    }
}