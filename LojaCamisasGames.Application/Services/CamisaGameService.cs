using LojaCamisasGames.Application.DTOs;
using LojaCamisasGames.Application.Interfaces;
using LojaCamisasGames.Domain.Entities;
using LojaCamisasGames.Domain.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LojaCamisasGames.Application.Services
{
    /// <summary>
    /// Serviço de aplicação que implementa a lógica de negócio para camisas.
    /// Faz a ponte entre a camada de apresentação e o domínio.
    /// </summary>
    public class CamisaGameService : ICamisaGameService
    {
        private readonly ICamisaGameRepository _camisaRepository;

        public CamisaGameService(ICamisaGameRepository camisaRepository)
        {
            _camisaRepository = camisaRepository;
        }

        public async Task<IEnumerable<CamisaGameDto>> GetAllAsync()
        {
            var camisas = await _camisaRepository.GetAllAsync();
            // Mapster converte entidades em DTOs automaticamente
            return camisas.Adapt<IEnumerable<CamisaGameDto>>();
        }

        public async Task<CamisaGameDto?> GetByIdAsync(int id)
        {
            var camisa = await _camisaRepository.GetByIdAsync(id);
            return camisa?.Adapt<CamisaGameDto>();
        }

        public async Task<CamisaGameDto> CreateAsync(CamisaGameCreateDto dto)
        {
            var entidade = dto.Adapt<CamisaGame>();
            entidade.DataCadastro = DateTime.Now;

            await _camisaRepository.AddAsync(entidade);

            return entidade.Adapt<CamisaGameDto>();
        }

        public async Task<bool> UpdateAsync(CamisaGameUpdateDto dto)
        {
            var existente = await _camisaRepository.GetByIdAsync(dto.Id);
            if (existente == null)
                return false;

            // Aplica alterações do DTO na entidade já rastreada pelo EF
            dto.Adapt(existente);

            await _camisaRepository.UpdateAsync(existente);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existente = await _camisaRepository.GetByIdAsync(id);
            if (existente == null)
                return false;

            await _camisaRepository.DeleteAsync(existente);
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            var existente = await _camisaRepository.GetByIdAsync(id);
            return existente != null;
        }

        public async Task<IEnumerable<CamisaGameDto>> GetByJogoAsync(string jogo)
        {
            var camisas = await _camisaRepository.GetByJogoAsync(jogo);
            return camisas.Adapt<IEnumerable<CamisaGameDto>>();
        }

        public async Task<IEnumerable<CamisaGameDto>> GetDisponiveisAsync()
        {
            var camisas = await _camisaRepository.GetDisponiveisAsync();
            return camisas.Adapt<IEnumerable<CamisaGameDto>>();
        }
    }
}