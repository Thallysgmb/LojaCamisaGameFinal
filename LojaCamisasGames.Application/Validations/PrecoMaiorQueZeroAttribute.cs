using System;
using System.ComponentModel.DataAnnotations;

namespace LojaCamisasGames.Application.Validations
{
    /// <summary>
    /// Validação personalizada para garantir que o preço seja maior que zero.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class PrecoMaiorQueZeroAttribute : ValidationAttribute
    {
        public PrecoMaiorQueZeroAttribute()
        {
            ErrorMessage = "O preço deve ser maior que zero.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            if (value is decimal preco && preco > 0)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(ErrorMessage);
        }
    }
}