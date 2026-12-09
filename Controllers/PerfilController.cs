
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModel;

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
        var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var model = new EditarPerfilViewModel
        {
            
        }

        return View();
    }
    
}