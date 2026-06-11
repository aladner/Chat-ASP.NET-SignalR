using Chat.MVC.Hubs;
using Chat.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Chat.MVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ClaimService _claimService;
        private readonly IHubContext<MensajeHub> _mensajeHub;

        public HomeController(ClaimService claimService
            , IHubContext<MensajeHub> mensajeHub)
        {
            _claimService = claimService;
            _mensajeHub = mensajeHub;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> EnviarMensaje(string mensaje)
        {
            string usuario = _claimService.ObtenerUsuario();

            await _mensajeHub.Clients.Group("chat-publico").SendAsync("NuevoMensaje", usuario, mensaje);

            return Ok();
        }


    }
}
