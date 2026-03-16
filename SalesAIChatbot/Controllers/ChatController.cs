using Microsoft.AspNetCore.Mvc;
using SalesAIChatbot.Services;

namespace SalesAIChatbot.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _service;

        public ChatController(ChatService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Ask(string question)
        {
            var result = _service.Ask(question);

            return Ok(result);
        }
    }
}