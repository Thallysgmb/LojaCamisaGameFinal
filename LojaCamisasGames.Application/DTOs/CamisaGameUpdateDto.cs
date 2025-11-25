using LojaCamisasGames.Application.Validations;
using System;
using System.ComponentModel.DataAnnotations;

namespace LojaCamisasGames.Application.DTOs
{
    /// <summary>
    /// DTO para atualização de camisas existentes.
    /// </summary>
    public class CamisaGameUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da camisa é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        [Display(Name = "Nome da Camisa")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome do time é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome do time deve ter no máximo 100 caracteres")]
        [Display(Name = "Time")]
        public string NomeTime { get; set; } = string.Empty;

        [Required(ErrorMessage = "O jogo é obrigatório")]
        [StringLength(50, ErrorMessage = "O jogo deve ter no máximo 50 caracteres")]
        [Display(Name = "Jogo")]
        public string Jogo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tamanho é obrigatório")]
        [StringLength(5, ErrorMessage = "O tamanho deve ter no máximo 5 caracteres")]
        [TamanhoValido]
        [Display(Name = "Tamanho")]
        public string Tamanho { get; set; } = string.Empty;

        [Required(ErrorMessage = "A cor é obrigatória")]
        [StringLength(50, ErrorMessage = "A cor deve ter no máximo 50 caracteres")]
        [Display(Name = "Cor")]
        public string Cor { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, 10000.00, ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 10.000,00")]
        [PrecoMaiorQueZero]
        [Display(Name = "Preço (R$)")]
        [DataType(DataType.Currency)]
        public decimal Preco { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "A quantidade deve ser maior ou igual a zero")]
        [Display(Name = "Estoque")]
        public int QuantidadeEstoque { get; set; }

        [Display(Name = "Disponível")]
        public bool Disponivel { get; set; } = true;

        [Display(Name = "Cadastrado em")]
        [DataType(DataType.DateTime)]
        public DateTime DataCadastro { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória")]
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }
    }
}