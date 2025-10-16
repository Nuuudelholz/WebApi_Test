using Microsoft.AspNetCore.Mvc;

namespace HelloApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public string Hello() => "Привет, ASP.NET Core работает!";

        [HttpGet("{name}")]
        public string HelloByName(string name)
        {
            return $"Привет, {name}!";
        }
    }
}
