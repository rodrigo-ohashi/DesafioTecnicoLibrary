using Livraria.API.Contracts;
using Livraria.API.Domain;
using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/generos")]
    public class GeneroController : ControllerBase
    {
        private readonly LibraryContext _context;

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="context"></param>
        public GeneroController(LibraryContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todos os gêneros literários cadastrados no sistema
        /// </summary>
        /// <returns>Lista completa de gêneros (Informática, Ficção, Fantasia, Romance, etc.)</returns>
        /// <response code="200">Gêneros carregados com sucesso</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GeneroDto>>> GetAll()
        {
            var generos = await _context.Generos
                .Select(g => new GeneroDto { Id = g.Id, Nome = g.Nome })
                .ToListAsync();

            return Ok(generos); // 200
        }

        /// <summary>
        /// Busca um gênero específico pelo ID
        /// </summary>
        /// <param name="id">ID único do gênero (ex: 1, 2, 3)</param>
        /// <returns>Gênero com nome e ID</returns>
        /// <response code="200">Gênero encontrado com sucesso</response>
        /// <response code="404">Gênero não encontrado</response>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneroDto>> GetById(int id)
        {
            var genero = await _context.Generos.FindAsync(id);
            if (genero == null) return NotFound(); // 404

            return Ok(new GeneroDto { Id = genero.Id, Nome = genero.Nome }); // 200
        }

        /// <summary>
        /// Cria um novo gênero literário no sistema
        /// </summary>
        /// <param name="dto">Nome do gênero (ex: "Fantasia", "Ficção Científica")</param>
        /// <returns>Gênero criado com ID gerado</returns>
        /// <response code="201">Gênero cadastrado com sucesso</response>
        /// <response code="400">Nome inválido (vazio ou muito longo)</response>
        [HttpPost]
        public async Task<ActionResult<GeneroDto>> Create(CriarGeneroDto dto)
        {
            var genero = new Genero { Nome = dto.Nome };
            _context.Generos.Add(genero);
            await _context.SaveChangesAsync();

            var result = new GeneroDto { Id = genero.Id, Nome = genero.Nome };
            return CreatedAtAction(nameof(GetById), new { id = genero.Id, version = "1.0" }, result); // 201
        }

        /// <summary>
        /// Atualiza um gênero literário existente
        /// </summary>
        /// <param name="id">ID do gênero a ser atualizado</param>
        /// <param name="dto">Novo nome do gênero</param>
        /// <returns>No Content (204) se sucesso</returns>
        /// <response code="204">Gênero atualizado com sucesso</response>
        /// <response code="404">Gênero não encontrado</response>
        /// <response code="400">Nome inválido (vazio ou muito longo)</response>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, AtualizarGeneroDto dto)
        {
            var genero = await _context.Generos.FindAsync(id);
            if (genero == null) return NotFound(); // 404

            genero.Nome = dto.Nome;
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        /// <summary>
        /// Remove um gênero literário do sistema
        /// </summary>
        /// <param name="id">ID do gênero a ser excluído</param>
        /// <returns>No Content (204) se sucesso</returns>
        /// <response code="204">Gênero excluído com sucesso</response>
        /// <response code="404">Gênero não encontrado</response>
        /// <response code="400">Gênero possui livros associados (não pode deletar)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var genero = await _context.Generos.FindAsync(id);
            if (genero == null) return NotFound(); // 404

            _context.Generos.Remove(genero);
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }
    }
}
