using Microsoft.AspNetCore.Mvc;
using LockDemoApi.Services;

namespace LockDemoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CounterController : ControllerBase
    {
        private readonly CounterService _counterService;

        public CounterController(CounterService counterService)
        {
            _counterService = counterService;
        }

        [HttpPost("increment")]
        public IActionResult Increment()
        {
            var value = _counterService.Increment();
            return Ok(value);
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_counterService.GetCount());
        }
    }
}