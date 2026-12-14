using ExoApi.DTOs;
using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoService _service;

        public ProjetosController(ProjetoService service)
        {
            _service = service;
        }

        // GET: api/projetos
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var projetos = await _service.Listar();

            return Ok(projetos);
        }

        // GET: api/projetos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var projeto = await _service.BuscarPorId(id);

            if (projeto == null)
            {
                return NotFound(new
                {
                    mensagem = "Projeto não encontrado."
                });
            }

            return Ok(projeto);
        }

        // POST: api/projetos
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Criar(ProjetoDTO dto)
        {
            var projeto = new Projeto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Status = dto.Status
            };

            await _service.Criar(projeto);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = projeto.Id },
                projeto
            );
        }

        // PUT: api/projetos/5
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Atualizar(int id, ProjetoDTO dto)
        {
            var projeto = new Projeto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Status = dto.Status
            };

            var atualizado = await _service.Atualizar(id, projeto);

            if (!atualizado)
            {
                return NotFound(new
                {
                    mensagem = "Projeto não encontrado."
                });
            }

            return NoContent();
        }

        // DELETE: api/projetos/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Excluir(int id)
        {
            var excluido = await _service.Excluir(id);

            if (!excluido)
            {
                return NotFound(new
                {
                    mensagem = "Projeto não encontrado."
                });
            }

            return NoContent();
        }
    }
}