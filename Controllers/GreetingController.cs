using Microsoft.AspNetCore.Mvc;

namespace OptionsDemoApi.Controllers;

[ApiController]
public class GreetingController(MessageService messageService) : ControllerBase
{
    [Route("greeting")]
    public ActionResult<string> Get()
    {
        return messageService.GetGreeting();
    }
}
