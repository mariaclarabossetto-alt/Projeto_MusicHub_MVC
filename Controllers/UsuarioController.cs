using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub.ViewModels;

namespace Projeto_MusicHub.Controllers;

[Authorize(Roles = "Administrador")]

public class UsuarioController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        return View(new CadastrarUsuarioViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if (model.TipoUsuario != "Cliente" && model.TipoUsuario != "Administrador")
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido.");

        bool emailExiste = await _context.Usuario.AnyAsync(U => U.Email == model.Email);

        if (emailExiste)
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido");
            }
        }


        Usuario usuario = new Usuario
        {
            Nome = model.Nome,
            Email = model.Email,
            Celular = model.Celular,
            DataCadastro = DateTime.Now,
            Excluido = false
        };

        if (model.Foto != null)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;
            var caminho = Path.Combine(pasta, nomeArquivo);
            
            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

            usuario.CaminhoFoto = "/imgs/usuarios/" + nomeArquivo;
        }

        if (model.TipoUsuario == "Cliente")
        {
            Cliente cliente = new Cliente
            {
              IdClienteNavigation = usuario
            };

            _context.Cliente.Add(cliente);
        }

        if (model.TipoUsuario == "Administrador")
        {
            Administrador administrador = new Administrador
            {
              IdAdminNavigation = usuario
            };
        }

        _context.Usuario.Add(usuario);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário cadastrado com sucesso";

        return RedirectToAction(nameof(Cadastrar));
    }
}