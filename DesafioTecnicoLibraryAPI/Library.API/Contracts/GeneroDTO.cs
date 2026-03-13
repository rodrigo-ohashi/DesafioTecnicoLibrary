using System.ComponentModel.DataAnnotations;

namespace Livraria.API.Contracts
{
    /// <summary>
    /// Modelo de transferência de dados da tabela Gênero (DTO) para API
    /// </summary>
    public class GeneroDto
    {
        [Display(Name = "Código do Gênero")]
        public int Id { get; set; }
        
        [Display(Name = "Nome do Gênero")]
        public string? Nome { get; set; }
    }

    /// <summary>
    /// Modelo de cadastro de um gênero para API
    /// </summary>
    public class CriarGeneroDto
    {
        [Required(ErrorMessage = "Nome obrigatório")]
        [StringLength(100, MinimumLength = 2)]
        public string? Nome { get; set; }
    }

    /// <summary>
    /// Modelo para atualizar um gênero para API
    /// </summary>
    public class AtualizarGeneroDto
    {
        [Required(ErrorMessage = "Nome obrigatório")]
        [StringLength(100, MinimumLength = 2)]
        public string? Nome { get; set; }
    }
}
