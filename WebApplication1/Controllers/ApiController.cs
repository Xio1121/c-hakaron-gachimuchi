// (?) - прочитать подробнее что это 

using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[ApiController] // атрибут (?)
[Route("api/[controller]")] // типа адреса, чтобы достучатся до апиконтроллера 
public class ApiController : Controller
{
}