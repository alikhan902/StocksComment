using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Extensions;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/balance")]
    [ApiController]
    public class BalanceController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public BalanceController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("userBalance")]
        [Authorize]
        public async Task<IActionResult> Balance()
        {
            var userBalance = (await _userManager.FindByNameAsync(User.GetUsername()))?.Balance;
            return Ok(userBalance);
        }
    }
}
