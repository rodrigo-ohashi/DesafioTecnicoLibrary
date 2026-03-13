using Livraria.API.Contracts;
using Livraria.API.Domain;
using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Livraria.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/livros")]
    public class LivroController : ControllerBase
    {
        private readonly LibraryContext _context;

        /// <summary>
        /// Construtor
        /// </summary>
        /// <param name="context"></param>
        public LivroController(LibraryContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todos os livros com detalhes de autor e gênero
        /// </summary>
        /// <returns>Lista completa de livros com nome do autor e gênero</returns>
        /// <response code="200">Livros carregados com sucesso</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LivroDto>>> GetAll()
        {
            var livros = await _context.Livros
                .Include(b => b.Autor)
                .Include(b => b.Genero)
                .Select(b => new LivroDto
                {
                    Id = b.Id,
                    Titulo = b.Titulo,
                    AutorId = b.AutorId,
                    GeneroId = b.GeneroId,
                    AutorNome = b.Autor!.Nome,
                    GeneroNome = b.Genero!.Nome
                })
                .ToListAsync();

            return Ok(livros); // 200
        }

        /// <summary>
        /// Busca um livro específico pelo ID com detalhes completos
        /// </summary>
        /// <param name="id">ID único do livro (ex: 1, 2, 3)</param>
        /// <returns>Livro com título, autor e gênero</returns>
        /// <response code="200">Livro encontrado com sucesso</response>
        /// <response code="404">Livro não encontrado</response>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LivroDto>> GetById(int id)
        {
            var livro = await _context.Livros
                .Include(b => b.Autor)
                .Include(b => b.Genero)
                .Where(b => b.Id == id)
                .Select(b => new LivroDto
                {
                    Id = b.Id,
                    Titulo = b.Titulo,
                    AutorId = b.AutorId,
                    GeneroId = b.GeneroId,
                    AutorNome = b.Autor!.Nome,
                    GeneroNome = b.Genero!.Nome
                })
                .FirstOrDefaultAsync();

            if (livro == null)
                return NotFound(); // 404

            return Ok(livro); // 200
        }

        /// <summary>
        /// Cria um novo livro do sistema
        /// </summary>
        /// <param name="dto">Dados do livro (título, autorId, generoId)</param>
        /// <returns>Livro criado com detalhes de autor e gênero</returns>
        /// <response code="201">Livro cadastrado com sucesso</response>
        /// <response code="400">Autor ou gênero inválido (não existe)</response>
        [HttpPost]
        public async Task<ActionResult<LivroDto>> Create(CriarLivroDto dto)
        {
            // Regra de negócio: autor e gênero devem existir
            var autorExiste = await _context.Autores.AnyAsync(a => a.Id == dto.AutorId);
            var generoExiste = await _context.Generos.AnyAsync(g => g.Id == dto.GeneroId);

            if (!autorExiste || !generoExiste)
                return BadRequest("Autor ou gênero inválido."); // 400

            var livro = new Livro
            {
                Titulo = dto.Titulo,
                AutorId = dto.AutorId,
                GeneroId = dto.GeneroId
            };

            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();

            // Buscar com includes para montar DTO de saída
            var result = await _context.Livros
                .Include(b => b.Autor)
                .Include(b => b.Genero)
                .Where(b => b.Id == livro.Id)
                .Select(b => new LivroDto
                {
                    Id = b.Id,
                    Titulo = b.Titulo,
                    AutorId = b.AutorId,
                    GeneroId = b.GeneroId,
                    AutorNome = b.Autor!.Nome,
                    GeneroNome = b.Genero!.Nome
                })
                .FirstAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id, version = "1.0" },
                result
            ); // 201
        }

        /// <summary>
        /// Atualiza um livro existente do sistema
        /// </summary>
        /// <param name="id">ID do livro a ser atualizado</param>
        /// <param name="dto">Novos dados (título, autorId, generoId)</param>
        /// <returns>No Content (204) se sucesso</returns>
        /// <response code="204">Livro atualizado com sucesso</response>
        /// <response code="404">Livro não encontrado</response>
        /// <response code="400">Autor ou gênero inválido</response>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, AtualizarLivroDto dto)
        {
            var livro = await _context.Livros.FindAsync(id);
            if (livro == null)
                return NotFound(); // 404

            // Regra de negócio: autor e gênero devem existir
            var autorExiste = await _context.Autores.AnyAsync(a => a.Id == dto.AutorId);
            var generoExiste = await _context.Generos.AnyAsync(g => g.Id == dto.GeneroId);

            if (!autorExiste || !generoExiste)
                return BadRequest("Autor ou gênero inválido."); // 400

            livro.Titulo = dto.Titulo;
            livro.AutorId = dto.AutorId;
            livro.GeneroId = dto.GeneroId;

            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }

        /// <summary>
        /// Remove um livro específico do sistema
        /// </summary>
        /// <param name="id">ID do livro a ser excluído</param>
        /// <returns>No Content (204) se sucesso</returns>
        /// <response code="204">Livro excluído com sucesso</response>
        /// <response code="404">Livro não encontrado</response>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var livro = await _context.Livros.FindAsync(id);
            if (livro == null)
                return NotFound(); // 404

            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();

            return NoContent(); // 204
        }
    }
}
