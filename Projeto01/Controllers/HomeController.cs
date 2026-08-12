using Microsoft.AspNetCore.Mvc;
using Projeto01.Models;
using System.Diagnostics;

namespace Projeto01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }



        public IActionResult MediaA()
        {
            return View();
        }

        [HttpPost]
        public IActionResult MediaA(Media valor)
        {
            valor.Res = (valor.Nota1 + valor.Nota2 + valor.Nota3) / 3;
            ViewBag.MediaRes = valor.Res;
            return View();
        }

        [HttpPost]
        public IActionResult outrasomaA(outrasoma valor)
        {
            valor.Resbase = (valor.Base1 + valor.Base2);
            ViewBag.SomaRes = valor.Resbase;
            return View();
        }


        public IActionResult outrasomaA()
        {
            return View();
        }





        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
