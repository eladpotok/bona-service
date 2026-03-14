using Bona.WebApi.Entities;
using Bona.WebApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bona.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SayHelloController(ILogger<SayHelloController> logger, ISayHelloManager sayHelloManager) : ControllerBase
    {
        
        [HttpPost("sayHello")]
        public async Task<IActionResult> SayHello([FromBody] SayHelloModelApi helloModel)
        {
            await sayHelloManager.SayHello(helloModel);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetHellos()
        {
            var result = await sayHelloManager.GetAllHellos();
            return Ok(result);
        }

        [HttpGet("{helloId}/hello")]
        public async Task<IActionResult> GetHello(string helloId)
        {
            try
            {
                var result = await sayHelloManager.GetHelloById(helloId);
                return Ok(result);
            }
            catch (Exception e)
            {
                return NotFound();
            }
        }
    }
}
