using System.ComponentModel.DataAnnotations;

namespace Livraria.API.Contracts
{
    /// <summary>
    /// Modelo de transferência de dados da tabela Autor (DTO) para API
    /// </summary>
    public class AutorDto
    {
        [Display(Name = "Código do Autor")]
        public int Id { get; set; }

        [Display(Name = "Nome do Autor")]
        public string? Nome { get; set; }
    }

    /// <summary>
    /// Modelo de cadastro de um autor para API
    /// </summary>
    public class CriarAutorDto
    {
        [Required(ErrorMessage = "Nome obrigatório")]
        [StringLength(150, MinimumLength = 2)]
        public string? Nome { get; set; }
    }

    /// <summary>
    /// Modelo para atualizar um autor para API
    /// </summary>
    public class AtualizarAutorDto
    {
        [Required(ErrorMessage = "Nome obrigatório")]
        [StringLength(150, MinimumLength = 2)]
        public string? Nome { get; set; }
    }
}
