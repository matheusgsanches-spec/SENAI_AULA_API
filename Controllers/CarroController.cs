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
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro { Id = 1, Modelo = "Civic", Marca = "Honda" }
        };

        [HttpGet]
        public IActionResult ListarCarros()
        {
            return Ok(carros);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarCarroPorId(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
                return NotFound("Carro não encontrado.");

            return Ok(carro);
        }

        [HttpPost]
        public IActionResult CadastrarCarro([FromBody] Carro carro)
        {
            carro.Id = carros.Count + 1;
            carros.Add(carro);

            return Ok(carro);
        }

        [HttpPut("{id}")]
        public IActionResult EditarCarro(int id, [FromBody] Carro carroAtualizado)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
                return NotFound("Carro não encontrado.");

            carro.Modelo = carroAtualizado.Modelo;
            carro.Marca = carroAtualizado.Marca;

            return Ok(carro);
        }

        [HttpDelete("{id}")]
        public IActionResult ExcluirCarro(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
                return NotFound("Carro não encontrado.");

            carros.Remove(carro);

            return Ok("Carro excluído com sucesso.");
        }
    }
}