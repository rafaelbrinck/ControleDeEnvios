using ControleEnvios.Dtos;
using ControleEnvios.Modals;
using ControleEnvios.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleEnvios.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase // Fix: inherit from ControllerBase to access NotFound
    {
        private readonly ProdutoService _produtoService;
        public ProdutoController(ProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProdutoReadDto>>> GetAll()
        {
            var produtos = await _produtoService.GetAll();
            if (produtos == null || !produtos.Any())
            {
                return NotFound("Nenhum produto encontrado.");
            }
            return Ok(produtos);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoReadDto?>> GetById(int id)
        {
            var produto = await _produtoService.GetById(id);
            if (produto == null)
            {
                return NotFound($"Produto com ID {id} não encontrado.");
            }
            return Ok(produto);
        }

        [HttpPost]
        public async Task<ActionResult<ProdutoReadDto>> Insert(ProdutoCreatedDto produtoCreateDto)
        {
            if (produtoCreateDto == null)
            {
                return BadRequest("Dados do produto inválidos.");
            }
            var produto = new Produto
            {
                Nome = produtoCreateDto.Nome,
                Valor = produtoCreateDto.Valor,
                Peso = produtoCreateDto.Peso
            };
            var produtoInserido = await _produtoService.Insert(produto);
            return CreatedAtAction(nameof(GetById), new { id = produtoInserido.Id }, produtoInserido);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProdutoReadDto>> Update(ProdutoCreatedDto produto, int id)
        {
            if (produto == null || id <= 0)
            {
                return BadRequest("Dados do produto inválidos.");
            }
            try
            {
                var produtoAtualizado = await _produtoService.Update(produto, id);

                if(produtoAtualizado == null)
                {
                    return NotFound(new { message = "Produto não encontrado ou não pôde ser atualizado." });
                }
                return Ok(produtoAtualizado);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("ID inválido.");
            }
            var deleted = await _produtoService.Delete(id);
            if (!deleted)
            {
                return NotFound($"Produto com ID {id} não encontrado.");
            }
            return NoContent();
        }
    }
}
