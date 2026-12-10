
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModel;

namespace Projeto_MusicHub_MVC;

public class PerfilController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public PerfilController(AppDbContext context)
    {
        _context = context;
       
    }

    public IActionResult Index()
    {
        return View();  
    }

    [HttpGet]
    public async Task<IActionResult> VisualizarPerfil()
    {
        var idUserExiste = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);


        var usuario = await _context.Usuario.Include(u => u.Cliente)
        .Include(u => u.Administrador)
        .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if(!idUserExiste)
        {
            return NotFound();
        }

        var model = new EditarPerfilViewModel
        {
            Nome = usuario!.Nome,
            Email = usuario.Email,
            Celular = usuario.Celular
        };

        return View(model);
    }
    
}

