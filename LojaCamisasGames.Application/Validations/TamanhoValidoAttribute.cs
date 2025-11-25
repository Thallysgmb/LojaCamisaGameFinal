using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace LojaCamisasGames.Application.Validations
{
    /// <summary>
    /// Validação personalizada para tamanhos de camisa (PP, P, M, G, GG, XG).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class TamanhoValidoAttribute : ValidationAttribute
    {
        private static readonly string[] TamanhosValidos = { "PP", "P", "M", "G", "GG", "XG" };

        public TamanhoValidoAttribute()
        {
            ErrorMessage = "Tamanho inválido. Use PP, P, M, G, GG ou XG.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is string tamanho &&
                TamanhosValidos.Contains(tamanho.ToUpperInvariant()))
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage);
        }
    }
}