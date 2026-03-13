using Livraria.API.Contracts;
using Livraria.API.Controllers;
using Livraria.API.Domain;
using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Teste
{
    [ApiController]
    public class GeneroControllerTeste : ControllerBase, IDisposable
    {
        private readonly LibraryContext _context;
        private readonly GeneroController _controller;

        public GeneroControllerTeste()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new LibraryContext(options);
            _controller = new GeneroController(_context);
        }

        /// <summary>
        /// Método de teste para verificar se retorna a quantidade correta de gêneros cadastrados no banco de dados. 
        /// Ele não valida o conteúdo dos gêneros, apenas a quantidade. O teste é importante para garantir que o método GetAll 
        /// do controlador está retornando o número correto de gêneros cadastrados no banco de dados.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetAll_Count_ReturnOk()
        {
            // Arrange - Adiciona em memória os gêneros para o teste
            _context.Generos.AddRange
            (
                new Genero { Id = 1, Nome = "Gênero 1" },
                new Genero { Id = 2, Nome = "Gênero 2" }
            );
            await _context.SaveChangesAsync();

            // Act - Busca todos os gêneros
            var result = await _controller.GetAll();

            // Assert - VALIDA QUANTIDADE!
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var gênerosRetornados = Assert.IsType<List<GeneroDto>>(okResult.Value);
            Assert.Equal(2, gênerosRetornados.Count);
        }

        /// <summary>
        /// Método de teste para verificar se retorna o nome do gênero correto quando um ID existente é fornecido.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetById_IdExist_ReturnOk()
        {
            // Arrange - Adiciona em memória os gêneros para o teste
            _context.Generos.AddRange
            (
                new Genero { Id = 1, Nome = "Gênero 1" }
            );
            await _context.SaveChangesAsync();

            // Act - Busca o autor pelo ID
            var result = await _controller.GetById(1);

            // Assert - VALIDA CONTEÚDO!
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var generoDto = Assert.IsType<GeneroDto>(okResult.Value);

            Assert.Equal("Gênero 1", generoDto.Nome);
        }

        /// <summary>
        /// Método de teste para verificar se retorna BadRequest quando um nome de autor inválido é fornecido.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task Create_Invalid_ReturnBadRequestAsync()
        {
            // Arrange - Cria um autor com nome inválido (vazio) e adiciona um erro de validação ao ModelState do controlador
            var genero = new CriarGeneroDto { Nome = "" }; // Nome vazio = inválido
            _controller.ModelState.AddModelError("Nome", "Nome obrigatório");

            // Act - Tenta criar o gênero
            var result = await _controller.Create(genero);

            // Assert - VALIDA BAD REQUEST!
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
