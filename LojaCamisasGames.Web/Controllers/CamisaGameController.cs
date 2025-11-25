using LojaCamisasGames.Application.DTOs;
using LojaCamisasGames.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LojaCamisasGames.Web.Controllers
{
    public class CamisasGamesController : Controller
    {
        private readonly ICamisaGameService _camisaService;

        public CamisasGamesController(ICamisaGameService camisaService)
        {
            _camisaService = camisaService;
        }

        public async Task<IActionResult> Index()
        {
            var camisas = await _camisaService.GetAllAsync();
            return View(camisas);
        }
        [HttpGet]
        public async Task<IActionResult> Buscar(string termo)
        {
            if (string.IsNullOrWhiteSpace(termo))
            {
                var todas = await _camisaService.GetAllAsync();
                return PartialView("_ListaCamisasPartial", todas);
            }
            var porJogo = await _camisaService.GetByJogoAsync(termo);
            return PartialView("_ListaCamisasPartial", porJogo);
        }

    }
}
