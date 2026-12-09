
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;


namespace Projeto_MusicHub_MVC.Controllers
{
    
    public class MusicasController : Controller
    {
        private readonly AppDbContext _context;

        public MusicasController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Criar()
        {
            return View();
        }

    }
}