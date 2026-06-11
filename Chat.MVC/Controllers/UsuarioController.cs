using Chat.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Chat.MVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ClaimService _claimService;
        public UsuarioController(ClaimService claimService)
        {
            _claimService = claimService;
        }

        [Route("ingresar")]
        public IActionResult Index()
        {
            return View("Ingresar");
        }

        [HttpPost]
        public async Task<IActionResult> Ingresar(string nombre)
        {
            await _claimService.Ingresar(nombre);

            return Ok();
        }
    }
}
