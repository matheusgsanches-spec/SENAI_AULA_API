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
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente>()
        {
            new Cliente { Id = 1, Nome = "Matheus", Email = "matheus@email.com" },
            new Cliente { Id = 2, Nome = "João", Email = "joao@email.com" }
        };

        [HttpGet]
        public IActionResult ListarClientes()
        {
            return Ok(clientes);
        }

        [HttpPost]
        public IActionResult CadastrarCliente([FromBody] Cliente cliente)
        {
            cliente.Id = clientes.Count + 1;
            clientes.Add(cliente);

            return Ok(cliente);
        }

        [HttpPut("{id}")]
        public IActionResult EditarCliente(int id, [FromBody] Cliente clienteAtualizado)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            cliente.Nome = clienteAtualizado.Nome;
            cliente.Email = clienteAtualizado.Email;

            return Ok(cliente);
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirCliente(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            clientes.Remove(cliente);

            return Ok("Cliente excluído com sucesso.");
        }
    }
}