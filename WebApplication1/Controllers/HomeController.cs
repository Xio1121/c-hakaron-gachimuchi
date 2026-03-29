// (?) - прочитать что это такое потом .

using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;


namespace WebApplication1.Controllers;

public class HomeController : ApiController
{
    [HttpGet] //get (?)- чтение , post(?)  - отправка на сервер 
    public IActionResult Index()
    {
        return Ok("шалом");
    }

    [HttpGet("[action]")]
    public IActionResult GetAddress()

    {
        return Ok("ЫЫe");
    }

    [HttpPost("[action]")]
    public IActionResult Auth(LoginModel model)
    {
        return Ok($"ЫЫЕ? Азбука? -- Я раб божий юноу ноу ноу {model.Email} {model.Email}");
    }
}


// http статус код ( 200 , 401 ...) (?)