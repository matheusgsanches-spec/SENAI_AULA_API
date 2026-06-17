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
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "Mouse", Preco = 80, Quantidade = 10 },
            new Produto { Id = 2, Nome = "Teclado", Preco = 150, Quantidade = 5 }
        };

        [HttpGet]
        public IActionResult ListarProdutos()
        {
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        [HttpGet("preco-maior-que-100")]
        public IActionResult PrecoMaiorQue100()
        {
            var resultado = produtos.Where(p => p.Preco > 100).ToList();
            return Ok(resultado);
        }

        [HttpGet("pesquisar")]
        public IActionResult PesquisarPorNome(string nome)
        {
            var resultado = produtos
                .Where(p => p.Nome.ToLower().Contains(nome.ToLower()))
                .ToList();

            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult CadastrarProduto([FromBody] Produto produto)
        {
            produto.Id = produtos.Count + 1;
            produtos.Add(produto);

            return Ok(produto);
        }

        [HttpPost("created")]
        public IActionResult CadastrarComCreatedAtAction([FromBody] Produto produto)
        {
            produto.Id = produtos.Count + 1;
            produtos.Add(produto);

            return CreatedAtAction(nameof(BuscarPorId), new { id = produto.Id }, produto);
        }

        [HttpPut("alterar-nome/{id}")]
        public IActionResult AlterarNome(int id, [FromBody] Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produto.Nome = produtoAtualizado.Nome;

            return Ok(produto);
        }

        [HttpPut("alterar-preco/{id}")]
        public IActionResult AlterarPreco(int id, [FromBody] Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produto.Preco = produtoAtualizado.Preco;

            return Ok(produto);
        }

        [HttpPut("alterar-estoque/{id}")]
        public IActionResult AlterarEstoque(int id, [FromBody] Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produto.Quantidade = produtoAtualizado.Quantidade;

            return Ok(produto);
        }

        [HttpPut("nocontent/{id}")]
        public IActionResult AtualizarNoContent(int id, [FromBody] Produto produtoAtualizado)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produto.Nome = produtoAtualizado.Nome;
            produto.Preco = produtoAtualizado.Preco;
            produto.Quantidade = produtoAtualizado.Quantidade;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult RemoverProduto(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produtos.Remove(produto);

            return Ok("Produto removido com sucesso.");
        }

        [HttpDelete("todos")]
        public IActionResult ApagarTodos()
        {
            produtos.Clear();
            return Ok("Todos os produtos foram apagados.");
        }
    }
}