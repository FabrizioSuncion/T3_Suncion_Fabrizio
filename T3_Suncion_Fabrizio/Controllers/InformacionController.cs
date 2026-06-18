using Microsoft.AspNetCore.Mvc;

namespace T3_Suncion_Fabrizio.Controllers
{
    public class InformacionController : Controller
    {
        public IActionResult Arquitectura()
        {
            return View();
        }
        public IActionResult Disenio() 
        { 
         return View();
        }
    }
}
