namespace Livraria.API.Domain
{
    public class Livro
    {
        /// <summary>
        /// Código do livro
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do título do livro
        /// </summary>
        public string? Titulo { get; set; }

        /// <summary>
        /// Código do gênero (referência)
        /// </summary>
        public int GeneroId { get; set; }

        /// <summary>
        /// (referência) do gênero
        /// </summary>
        public Genero? Genero { get; set; }

        /// <summary>
        /// Código do autor (referência)
        /// </summary>
        public int AutorId { get; set; }

        /// <summary>
        /// (referência) do autor
        /// </summary>
        public Autor? Autor { get; set; }
    }
}
