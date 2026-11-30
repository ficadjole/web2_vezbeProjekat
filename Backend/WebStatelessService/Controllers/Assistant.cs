using Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ServiceFabric.Services.Remoting.Client;

namespace WebStatelessService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Assistant : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> QuestionAsk([FromBody]UserInputDTO userInput)
        {


            var serviceUri = new Uri("fabric:/ProjekatVezbeWeb/AssistantService");

            var proxy = ServiceProxy.Create<IAssistantService>(serviceUri);

            var result = await proxy.GetAssistantResponse(userInput.UserInput);

            return StatusCode(StatusCodes.Status202Accepted, result);

        }

    }
}
