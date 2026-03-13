namespace Livraria.API.Domain
{
    public class Genero
    {
        /// <summary>
        /// Código do gênero
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do gênero
        /// </summary>
        public string? Nome { get; set; }

        /// <summary>
        /// Lista de livros
        /// </summary>
        public ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
