using Livraria.API.Contracts;
using Livraria.API.Domain;
using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/autores")]
    public class AutorController : ControllerBase
    {
        private readonly LibraryContext _context;

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="context"></param>
        public AutorController(LibraryContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todos os autores cadastrados no sistema
        /// </summary>
        /// <returns>Lista completa de autores com nome e ID</returns>
        /// <response code="200">Autores encontrados com sucesso</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AutorDto>>> GetAll()
        {
            var autores = await _context.Autores
                .Select(g => new AutorDto { Id = g.Id, Nome = g.Nome })
                .ToListAsync();

            return Ok(autores); // 200
        }

        /// <summary>
        /// Busca um autor específico pelo ID
        /// </summary>
        /// <param name="id">ID único do autor (ex: 1, 2, 3)</param>
        /// <returns>Dados completos do autor encontrado</returns>
        /// <response code="200">Autor encontrado com sucesso</response>
        /// <response code="404">Autor não encontrado</response>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AutorDto>> GetById(int id)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor == null) return NotFound(); // 404

            return Ok(new AutorDto { Id = autor.Id, Nome = autor.Nome }); // 200
        }

        /// <summary>
        /// Cria um novo autor no sistema
        /// </summary>
        /// <param name="dto">Dados do novo autor (nome obrigatório)</param>
        /// <returns>Autor criado com ID gerado</returns>
        /// <response code="201">Autor criado com sucesso</response>
        /// <response code="400">Dados inválidos (nome vazio ou muito longo)</response>
        [HttpPost]
        public async Task<ActionResult<AutorDto>> Create(CriarAutorDto dto)
        {
            var autor = new Autor { Nome = dto.Nome };
            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();

            var result = new AutorDto { Id = autor.Id, Nome = autor.Nome };
            return CreatedAtAction(nameof(GetById), new { id = autor.Id, version = "1.0" }, result); // 201
        }

        /// <summary>
        /// Atualiza os dados de um autor existente
        /// </summary>
        /// <param name="id">ID do autor a ser atualizado</param>
        /// <param name="dto">Novos dados do autor (nome)</param>
        /// <returns>No Content (204) se sucesso</returns>
        /// <response code="204">Autor atualizado com sucesso</response>
        /// <response code="404">Autor não encontrado</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, AtualizarAutorDto dto)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor == null) return NotFound(); // 404

            autor.Nome = dto.Nome;
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        /// <summary>
        /// Remove um autor do sistema
        /// </summary>
        /// <param name="id">ID do autor a ser excluído</param>
        /// <returns>No Content (204) se sucesso</returns>
        /// <response code="204">Autor excluído com sucesso</response>
        /// <response code="404">Autor não encontrado</response>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor == null) return NotFound(); // 404

            _context.Autores.Remove(autor);
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }
    }
}
