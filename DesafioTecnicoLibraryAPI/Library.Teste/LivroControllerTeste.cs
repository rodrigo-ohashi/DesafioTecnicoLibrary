using Livraria.API.Contracts;
using Livraria.API.Controllers;
using Livraria.API.Domain;
using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Teste
{
    [ApiController]
    public class LivroControllerTeste : ControllerBase, IDisposable
    {
        private readonly LibraryContext _context;
        private readonly LivroController _controller;

        public LivroControllerTeste()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new LibraryContext(options);
            _controller = new LivroController(_context);
        }

        /// <summary>
        /// Método de teste para verificar se retorna a quantidade correta de livros cadastrados no banco de dados. 
        /// Ele não valida o conteúdo dos livros, apenas a quantidade. O teste é importante para garantir que o método GetAll 
        /// do controlador está retornando o número correto de livros cadastrados no banco de dados.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetAll_Count_ReturnOk()
        {
            // Arrange - Adiciona em memória os livros para o teste
            _context.Livros.AddRange
            (
                new Livro { Id = 1, Titulo = "Livro 1" },
                new Livro { Id = 2, Titulo = "Livro 2" }
            );
            await _context.SaveChangesAsync();

            // Act - Busca todos os livros
            var result = await _controller.GetAll();

            // Assert - VALIDA QUANTIDADE!
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var livrosRetornados = Assert.IsType<List<LivroDto>>(okResult.Value);
            Assert.Equal(2, livrosRetornados.Count);
        }

        /// <summary>
        /// Método de teste para verificar se retorna o nome do livro correto quando um ID existente é fornecido.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetById_IdExist_ReturnOk()
        {
            // Arrange - Adiciona em memória os livros para o teste
            _context.Livros.AddRange
            (
                new Livro { Id = 1, Titulo = "Título 1" }
            );
            await _context.SaveChangesAsync();

            // Act - Busca o livro pelo ID
            var result = await _controller.GetById(1);

            // Assert - VALIDA CONTEÚDO!
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var livroDto = Assert.IsType<LivroDto>(okResult.Value);

            Assert.Equal("Título 1", livroDto.Titulo);
        }

        /// <summary>
        /// Método de teste para verificar se retorna BadRequest quando um nome de livro inválido é fornecido.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task Create_Invalid_ReturnBadRequestAsync()
        {
            // Arrange - Cria um livro com nome inválido (vazio) e adiciona um erro de validação ao ModelState do controlador
            var livro = new CriarLivroDto { Titulo = "" }; // Titulo vazio = inválido
            _controller.ModelState.AddModelError("Titulo", "Titulo obrigatório");

            // Act - Tenta criar o livro
            var result = await _controller.Create(livro);

            // Assert - VALIDA BAD REQUEST!
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
