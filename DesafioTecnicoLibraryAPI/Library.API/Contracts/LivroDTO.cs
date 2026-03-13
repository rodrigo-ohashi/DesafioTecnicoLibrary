using System.ComponentModel.DataAnnotations;

namespace Livraria.API.Contracts
{
    /// <summary>
    /// Modelo de transferência de dados da tabela Livros (DTO) para API
    /// </summary>
    public class LivroDto
    {
        [Display(Name = "Código do Livro")]
        public int Id { get; set; }

        [Display(Name = "Título do Livro")]
        public string? Titulo { get; set; }

        [Display(Name = "Código do Gênero para referência")]
        public int GeneroId { get; set; }

        [Display(Name = "Nome do Gênero para referência")]
        public string? GeneroNome { get; set; }

        [Display(Name = "Código do Autor para referência")]
        public int AutorId { get; set; }

        [Display(Name = "Nome do Autor para referência")]
        public string? AutorNome { get; set; }
    }

    /// <summary>
    /// Modelo de cadastro de um livro para API
    /// </summary>
    public class CriarLivroDto
    {
        [Required(ErrorMessage = "Título obrigatório")]
        [StringLength(200, MinimumLength = 2)]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "Gênero obrigatório")]
        public int GeneroId { get; set; }

        [Required(ErrorMessage = "Autor obrigatório")]
        public int AutorId { get; set; }
    }

    /// <summary>
    /// Modelo para atualizar um livro para API
    /// </summary>
    public class AtualizarLivroDto
    {
        [Required(ErrorMessage = "Título obrigatório")]
        [StringLength(200, MinimumLength = 2)]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "Gênero obrigatório")]
        public int GeneroId { get; set; }

        [Required(ErrorMessage = "Autor obrigatório")]
        public int AutorId { get; set; }
    }
}
