using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskToDoAPI.Controllers
{
    [Route("apiv1/[controller]")]//يحدد المسار بتاعه
    [ApiController]
    public class BaseController : ControllerBase
    {
    }
}
