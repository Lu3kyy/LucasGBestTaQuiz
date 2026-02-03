
using Microsoft.AspNetCore.Mvc;
using LucasGBestTaQuiz.Models;


namespace LucasGBestTaQuiz.Controllers
{
    [ApiController]
    [Route("Utility")]
    public class UtilityController : ControllerBase
    {
        [HttpPost("SayHelloTwo")]
        public ActionResult<string> SayHelloTwo([FromBody] NameModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Name is required.");
            return $"hello {model.Name}";
        }

        [HttpGet("SayHello/{name}")]
        public ActionResult<string> SayHello(string name)
        {
            return $"hello {name}";
        }

        [HttpGet("ReverseIt/{input}")]
        public ActionResult<string> ReverseIt(string input)
        {
            if (input == null) return "";
            char[] arr = input.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        [HttpGet("AddTwoNumbers/{a:int}/{b:int}")]
        public ActionResult<int> AddTwoNumbers(int a, int b)
        {
            return a + b;
        }
    }
}
