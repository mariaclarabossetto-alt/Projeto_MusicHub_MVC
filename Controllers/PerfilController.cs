
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC;

public class PerfilController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public PerfilController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
       
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var idUserExiste = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);


        var usuario = await _context.Usuario.Include(u => u.Cliente)
        .Include(u => u.Administrador)
        .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if(usuario == null)
        {
            return NotFound();
        }

        var model = new EditarPerfilViewModel
        {
            Nome = usuario.Nome,
            Email = usuario.Email,
            Celular = usuario.Celular,
            CaminhoFoto = usuario.CaminhoFoto,
            TipoUsuario = usuario.Administrador != null ? "Administrador" : "Cliente"
        };

        return View(model);  
    }

    [HttpPost]
    public async Task<IActionResult> Index(EditarPerfilViewModel model)
    {
        var idUserExiste = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario);


        var usuario = await _context.Usuario.Include(u => u.Cliente)
        .Include(u => u.Administrador)
        .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if(usuario == null)
        {
            return NotFound();
        }

        model.TipoUsuario = usuario.Administrador != null ? "Administrador" : "Cliente";

        if




        return View();
    }
    
    
}

