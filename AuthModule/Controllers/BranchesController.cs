using AuthModule.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthModule.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BranchesController : ControllerBase
    {
        private readonly ILogger<BranchesController> _logger;
        private readonly IBranchService _branchService;
        public BranchesController(ILogger<BranchesController> logger)
        {
            _logger = logger;
        }
        
    }
}