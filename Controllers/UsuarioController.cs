using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub.ViewModels;

namespace Projeto_MusicHub_MVC.Controllers;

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

    private async Task CarregarUsuarios()
    {
        ViewBag.Usuarios = await _context.Usuario
            .OrderBy(u => u.Nome)
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        await CarregarUsuarios();
        return View(new CadastrarUsuarioViewModel());
    }


    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario.Include(u => u.Administrador).Include(u => u.Cliente)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);
        if (usuario == null) return NotFound();
        await CarregarUsuarios();
        return View("Cadastrar", new CadastrarUsuarioViewModel {
            IdUsuario = usuario.IdUsuario, Nome = usuario.Nome, Email = usuario.Email,
            Celular = usuario.Celular, TipoUsuario = usuario.Administrador != null ? "Administrador" : "Cliente",
            CaminhoFotoAtual = usuario.CaminhoFoto
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if (model.IdUsuario == 0 && string.IsNullOrWhiteSpace(model.Senha))
            ModelState.AddModelError(nameof(model.Senha), "Informe uma senha.");

        if (model.TipoUsuario != "Cliente" && model.TipoUsuario != "Administrador")
            ModelState.AddModelError(nameof(model.TipoUsuario), "Tipo de usuário inválido.");

        bool emailExiste = await _context.Usuario.AnyAsync(U => U.Email == model.Email && U.IdUsuario != model.IdUsuario);

        if (emailExiste)
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
            }
        }

        if (!ModelState.IsValid)
        {
            await CarregarUsuarios();
            return View(nameof(Cadastrar), model);
        }


        Usuario usuario;
        if (model.IdUsuario > 0)
        {
            usuario = await _context.Usuario.Include(u => u.Administrador).Include(u => u.Cliente)
                .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);
            if (usuario == null) return NotFound();
        }
        else
        {
            usuario = new Usuario { DataCadastro = DateTime.Now, Excluido = false };
            _context.Usuario.Add(usuario);
        }
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;
        usuario.Celular = model.Celular;
        if (!string.IsNullOrWhiteSpace(model.Senha))
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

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
            if (usuario.Administrador != null) _context.Administrador.Remove(usuario.Administrador);
            if (usuario.Cliente == null) usuario.Cliente = new Cliente { IdClienteNavigation = usuario };
        }
        else
        {
            if (usuario.Cliente != null) _context.Cliente.Remove(usuario.Cliente);
            if (usuario.Administrador == null) usuario.Administrador = new Administrador { IdAdminNavigation = usuario };
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = model.IdUsuario > 0 ? "Usuário atualizado com sucesso" : "Usuário cadastrado com sucesso";

        return RedirectToAction(nameof(Cadastrar));
    }
}