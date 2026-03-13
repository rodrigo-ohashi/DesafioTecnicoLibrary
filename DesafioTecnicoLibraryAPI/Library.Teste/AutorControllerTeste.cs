using Livraria.API.Contracts;
using Livraria.API.Controllers;
using Livraria.API.Domain;
using Livraria.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Teste
{
    [ApiController]
    public class AutorControllerTeste : ControllerBase, IDisposable
    {
        private readonly LibraryContext _context;
        private readonly AutorController _controller;

        public AutorControllerTeste()
        {
            var options = new DbContextOptionsBuilder<LibraryContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new LibraryContext(options);
            _controller = new AutorController(_context);
        }

        /// <summary>
        /// Método de teste para verificar se retorna a quantidade correta de autores cadastrados no banco de dados. 
        /// Ele não valida o conteúdo dos autores, apenas a quantidade. O teste é importante para garantir que o método GetAll 
        /// do controlador está retornando o número correto de autores cadastrados no banco de dados.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetAll_Count_ReturnOk()
        {
            // Arrange - Adiciona em memória os autores para o teste
            _context.Autores.AddRange
            (
                new Autor { Id = 1, Nome = "Autor 1" },
                new Autor { Id = 2, Nome = "Autor 2" }
            );
            await _context.SaveChangesAsync();

            // Act - Busca todos os autores
            var result = await _controller.GetAll();

            // Assert - VALIDA QUANTIDADE!
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var autoresRetornados = Assert.IsType<List<AutorDto>>(okResult.Value);
            Assert.Equal(2, autoresRetornados.Count);
        }

        /// <summary>
        /// Método de teste para verificar se retorna o nome do autor correto quando um ID existente é fornecido.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetById_IdExist_ReturnOk()
        {
            // Arrange - Adiciona em memória os autores para o teste
            _context.Autores.AddRange
            (
                new Autor { Id = 1, Nome = "Autor 1" }
            );
            await _context.SaveChangesAsync();

            // Act - Busca o autor pelo ID
            var result = await _controller.GetById(1);

            // Assert - VALIDA CONTEÚDO!
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var autorDto = Assert.IsType<AutorDto>(okResult.Value);

            Assert.Equal("Autor 1", autorDto.Nome);
        }

        /// <summary>
        /// Método de teste para verificar se retorna BadRequest quando um nome de autor inválido é fornecido.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task Create_Invalid_ReturnBadRequestAsync()
        {
            // Arrange - Cria um autor com nome inválido (vazio) e adiciona um erro de validação ao ModelState do controlador
            var autor = new CriarAutorDto { Nome = "" }; // Nome vazio = inválido
            _controller.ModelState.AddModelError("Nome", "Nome obrigatório");

            // Act - Tenta criar o autor
            var result = await _controller.Create(autor);

            // Assert - VALIDA BAD REQUEST!
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
