using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LojaCamisasGames.Domain.Entities
{
    /// <summary>
    /// Categoria de camisas (ex.: LOL, CS2, Valorant).
    /// Relação 1:N com CamisaGame.
    /// </summary>
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da categoria é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome da categoria deve ter no máximo 100 caracteres")]
        [Display(Name = "Categoria")]
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Coleção de camisas dessa categoria.
        /// </summary>
        public ICollection<CamisaGame> Camisas { get; set; } = new List<CamisaGame>();
    }
}