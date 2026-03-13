namespace Livraria.API.Domain
{
    public class Autor
    {
        /// <summary>
        /// Código do autor
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do autor
        /// </summary>
        public string? Nome { get; set; }

        /// <summary>
        /// Lista de livros
        /// </summary>
        public ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}
