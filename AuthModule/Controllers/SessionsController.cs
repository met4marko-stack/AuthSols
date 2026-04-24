using Microsoft.AspNetCore.Mvc;

namespace AuthModule.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly ILogger<SessionsController> _logger;   
        private readonly ISessionService _sessionService;
        public SessionsController(ILogger<SessionsController> logger)
        {
            _logger = logger;
        }
        
    }

    internal interface ISessionService
    {
    }
}