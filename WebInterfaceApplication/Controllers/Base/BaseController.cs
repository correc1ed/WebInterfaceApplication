using Microsoft.AspNetCore.Mvc;

namespace WebInterfaceApplication.API.Controllers.Abstract;

[ApiController]
[Route("api/webinterface/[controller]/[action]")]
public class BaseController : Controller
{

}
