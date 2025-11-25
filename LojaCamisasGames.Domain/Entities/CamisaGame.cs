using System;
using System.ComponentModel.DataAnnotations;

namespace LojaCamisasGames.Domain.Entities
{
    /// <summary>
    /// Entidade de domínio que representa uma camisa de time de e-sports.
    /// </summary>
    public class CamisaGame
    {
        /// <summary>
        /// Identificador único da camisa.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Nome da camisa (modelo).
        /// </summary>
        [Required(ErrorMessage = "O nome da camisa é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        [Display(Name = "Nome da Camisa")]
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Nome do time de e-sports.
        /// </summary>
        [Required(ErrorMessage = "O nome do time é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome do time deve ter no máximo 100 caracteres")]
        [Display(Name = "Time")]
        public string NomeTime { get; set; } = string.Empty;

        /// <summary>
        /// Nome do jogo (LOL, CS2, Valorant, etc.).
        /// </summary>
        [Required(ErrorMessage = "O jogo é obrigatório")]
        [StringLength(50, ErrorMessage = "O nome do jogo deve ter no máximo 50 caracteres")]
        [Display(Name = "Jogo")]
        public string Jogo { get; set; } = string.Empty;

        /// <summary>
        /// Tamanho da camisa (PP, P, M, G, GG, XG).
        /// </summary>
        [Required(ErrorMessage = "O tamanho é obrigatório")]
        [StringLength(5, ErrorMessage = "O tamanho deve ter no máximo 5 caracteres")]
        [Display(Name = "Tamanho")]
        public string Tamanho { get; set; } = string.Empty;

        /// <summary>
        /// Cor predominante da camisa.
        /// </summary>
        [Required(ErrorMessage = "A cor é obrigatória")]
        [StringLength(50, ErrorMessage = "A cor deve ter no máximo 50 caracteres")]
        [Display(Name = "Cor")]
        public string Cor { get; set; } = string.Empty;

        /// <summary>
        /// Preço de venda.
        /// </summary>
        [Range(0.01, 10000.00, ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 10.000,00")]
        [Display(Name = "Preço (R$)")]
        public decimal Preco { get; set; }

        /// <summary>
        /// Quantidade em estoque.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "A quantidade deve ser maior ou igual a zero")]
        [Display(Name = "Quantidade em Estoque")]
        public int QuantidadeEstoque { get; set; }

        /// <summary>
        /// Indica se a camisa está disponível para venda.
        /// </summary>
        [Display(Name = "Disponível")]
        public bool Disponivel { get; set; } = true;

        /// <summary>
        /// Data de cadastro da camisa no sistema.
        /// </summary>
        [Display(Name = "Data de Cadastro")]
        [DataType(DataType.DateTime)]
        public DateTime DataCadastro { get; set; } = DateTime.Now;

        /// <summary>
        /// Chave estrangeira para Categoria (relação 1:N).
        /// </summary>
        [Display(Name = "Categoria")]
        public int CategoriaId { get; set; }

        /// <summary>
        /// Navegação para a categoria.
        /// </summary>
        public Categoria Categoria { get; set; } = null!;
    }
}