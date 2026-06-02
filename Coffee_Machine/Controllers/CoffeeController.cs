using Coffee_Machine_Core.Coffee;
using Coffee_Machine_DTO.Coffee;
using Coffee_Machine_Utilities;
using Microsoft.AspNetCore.Mvc;

namespace Coffee_Machine_API.Controllers
{
    [Route("[Coffee]")]
    [ApiController]
    public class CoffeeController : ControllerBase
    {
        private readonly ICoffeeService _service;

        public CoffeeController(ICoffeeService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("get/brew-coffee")]
        public async Task<IActionResult> GetBrewCoffee([FromQuery] APICredentials credentials, [FromQuery] GetBrewCoffee param)
        {
            return await _service.GetBrewCoffee(credentials, param).ConfigureAwait(true);
        }

    }
}
