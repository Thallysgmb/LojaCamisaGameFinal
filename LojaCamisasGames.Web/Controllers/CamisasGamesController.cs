using LojaCamisasGames.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LojaCamisasGames.Web.Controllers
{
    /// <summary>
    /// Controller MVC para listagem e busca de camisas.
    /// </summary>
    public class CamisasGamesController : Controller
    {
        private readonly ICamisaGameService _camisaService;

        public CamisasGamesController(ICamisaGameService camisaService)
        {
            _camisaService = camisaService;
        }

        // GET: /CamisasGames
        public async Task<IActionResult> Index()
        {
            var camisas = await _camisaService.GetAllAsync();
            return View(camisas);
        }

        // GET: /CamisasGames/Buscar?termo=...
        // Action chamada via AJAX para atualizar a lista sem recarregar a página.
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