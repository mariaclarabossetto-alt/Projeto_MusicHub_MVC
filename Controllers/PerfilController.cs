

using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;

namespace Projeto_MusicHub_MVC;

public class PerfilController : Controller
{
    private readonly AppDbContext _context;

    public PerfilController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();  
    }

    [HttpGet]
    public IActionResult VisualizarPerfil()
    {
        return View();
    }
    
}