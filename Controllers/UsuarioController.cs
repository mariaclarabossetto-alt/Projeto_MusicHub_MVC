using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub.ViewModels;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(
        AppDbContext context,
        IWebHostEnvironment environment,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    private async Task CarregarUsuarios()
    {
        ViewBag.Usuarios = await _context.Usuario
            .Where(u => u.Excluido != true)
            .OrderBy(u => u.Nome)
            .ToListAsync();
    }

    private static bool ExtensaoImagemValida(string fileName)
    {
        var extensao = Path.GetExtension(fileName).ToLowerInvariant();
        string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };
        return extensoesPermitidas.Contains(extensao);
    }

    private async Task<string?> SalvarFotoAsync(IFormFile? foto)
    {
        if (foto == null || foto.Length == 0)
            return null;

        var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
        Directory.CreateDirectory(pasta);

        var extensao = Path.GetExtension(foto.FileName).ToLowerInvariant();
        var nomeArquivo = Guid.NewGuid().ToString() + extensao;
        var caminho = Path.Combine(pasta, nomeArquivo);

        await using var stream = new FileStream(caminho, FileMode.Create);
        await foto.CopyToAsync(stream);

        return "/imgs/usuarios/" + nomeArquivo;
    }

    private void RemoverArquivoSeExistir(string? caminhoRelativo)
    {
        if (string.IsNullOrWhiteSpace(caminhoRelativo))
            return;

        var caminhoFisico = Path.Combine(_environment.WebRootPath, caminhoRelativo.TrimStart('/', '\\'));
        if (System.IO.File.Exists(caminhoFisico))
        {
            System.IO.File.Delete(caminhoFisico);
        }
    }

    // =====================================================================
    // 1. LISTAR (GET: /Usuario)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Index(string? busca, string? perfil)
    {
        var query = _context.Usuario
            .AsNoTracking()
            .Where(u => u.Excluido != true);

        if (!string.IsNullOrWhiteSpace(busca))
        {
            query = query.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca) ||
                (u.Celular != null && u.Celular.Contains(busca)));
        }

        if (perfil == "Administrador")
        {
            query = query.Where(u => _context.Administrador.Any(a => a.IdAdmin == u.IdUsuario));
        }
        else if (perfil == "Cliente")
        {
            query = query.Where(u => _context.Cliente.Any(c => c.IdCliente == u.IdUsuario));
        }

        ViewBag.Busca = busca;
        ViewBag.Perfil = perfil;

        var usuarios = await query
            .OrderByDescending(u => u.IdUsuario)
            .Select(u => new UsuarioListaViewModel
            {
                IdUsuario = u.IdUsuario,
                Nome = u.Nome,
                Email = u.Email,
                Celular = u.Celular ?? "-",
                CaminhoFoto = u.CaminhoFoto,
                DataCadastro = u.DataCadastro,
                Perfil = _context.Administrador.Any(a => a.IdAdmin == u.IdUsuario)
                    ? "Administrador"
                    : _context.Cliente.Any(c => c.IdCliente == u.IdUsuario)
                        ? "Cliente"
                        : "Sem perfil"
            })
            .ToListAsync();

        return View(usuarios);
    }

    // =====================================================================
    // 2. CADASTRAR (GET: /Usuario/Cadastrar)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        await CarregarUsuarios();
        return View(new CadastrarUsuarioViewModel());
    }

    // =====================================================================
    // 2. CADASTRAR (POST: /Usuario/Cadastrar)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        if (model.TipoUsuario != "Cliente" && model.TipoUsuario != "Administrador")
            ModelState.AddModelError(nameof(model.TipoUsuario), "Tipo de usuário inválido.");

        bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);
        if (emailExiste)
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");

        if (model.Foto is { Length: > 0 } && !ExtensaoImagemValida(model.Foto.FileName))
        {
            ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarUsuarios();
            return View(nameof(Cadastrar), model);
        }

        string? caminhoFotoSalva = null;

        try
        {
            Usuario usuario = new Usuario
            {
                Nome = model.Nome,
                Email = model.Email,
                Celular = model.Celular,
                DataCadastro = DateTime.Now,
                Excluido = false
            };

            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

            if (model.Foto is { Length: > 0 })
            {
                caminhoFotoSalva = await SalvarFotoAsync(model.Foto);
                usuario.CaminhoFoto = caminhoFotoSalva;
            }

            if (model.TipoUsuario == "Cliente")
            {
                _context.Cliente.Add(new Cliente { IdClienteNavigation = usuario });
            }
            else if (model.TipoUsuario == "Administrador")
            {
                _context.Administrador.Add(new Administrador { IdAdminNavigation = usuario });
            }

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário cadastrado com sucesso";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            RemoverArquivoSeExistir(caminhoFotoSalva);
            ModelState.AddModelError(string.Empty, "Erro ao cadastrar o usuário. Tente novamente.");
            await CarregarUsuarios();
            return View(nameof(Cadastrar), model);
        }
    }

    // =====================================================================
    // 3. EDITAR (GET: /Usuario/Editar/5)
    // =====================================================================
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id && u.Excluido != true);

        if (usuario == null)
            return NotFound();

        bool ehAdmin = await _context.Administrador.AnyAsync(a => a.IdAdmin == id);

        var vm = new EditarUsuarioViewModel
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Celular = usuario.Celular ?? string.Empty,
            CaminhoFotoAtual = usuario.CaminhoFoto,
            TipoUsuario = ehAdmin ? "Administrador" : "Cliente"
        };

        return View(vm);
    }

    // =====================================================================
    // 3. EDITAR (POST: /Usuario/Editar)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
    {
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario && u.Excluido != true);

        if (usuario == null)
            return NotFound();

        if (model.TipoUsuario != "Cliente" && model.TipoUsuario != "Administrador")
            ModelState.AddModelError(nameof(model.TipoUsuario), "Tipo de usuário inválido.");

        bool emailEmUso = await _context.Usuario
            .AnyAsync(u => u.Email == model.Email && u.IdUsuario != model.IdUsuario);

        if (emailEmUso)
            ModelState.AddModelError(nameof(model.Email), "Este e-mail já está em uso por outro usuário.");

        if (model.Foto is { Length: > 0 } && !ExtensaoImagemValida(model.Foto.FileName))
        {
            ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, JPEG, PNG ou WEBP.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? novaFoto = null;

        try
        {
            if (model.Foto is { Length: > 0 })
            {
                novaFoto = await SalvarFotoAsync(model.Foto);
                RemoverArquivoSeExistir(usuario.CaminhoFoto);
                usuario.CaminhoFoto = novaFoto;
            }

            usuario.Nome = model.Nome;
            usuario.Email = model.Email;
            usuario.Celular = model.Celular;

            if (!string.IsNullOrWhiteSpace(model.NovaSenha))
            {
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.NovaSenha);
            }

            // Atualiza perfil (Administrador <-> Cliente) se houver mudança
            var adminAtual = await _context.Administrador.FindAsync(usuario.IdUsuario);
            var clienteAtual = await _context.Cliente.FindAsync(usuario.IdUsuario);

            if (model.TipoUsuario == "Administrador")
            {
                if (clienteAtual != null)
                    _context.Cliente.Remove(clienteAtual);

                if (adminAtual == null)
                    _context.Administrador.Add(new Administrador { IdAdmin = usuario.IdUsuario });
            }
            else if (model.TipoUsuario == "Cliente")
            {
                if (adminAtual != null)
                    _context.Administrador.Remove(adminAtual);

                if (clienteAtual == null)
                    _context.Cliente.Add(new Cliente { IdCliente = usuario.IdUsuario });
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário atualizado com sucesso";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            RemoverArquivoSeExistir(novaFoto);
            ModelState.AddModelError(string.Empty, "Erro ao atualizar o usuário. Tente novamente.");
            return View(model);
        }
    }

    // =====================================================================
    // 4. EXCLUIR (POST: /Usuario/Excluir/5)
    // =====================================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var idLogadoStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(idLogadoStr, out int idLogado) && idLogado == id)
        {
            TempData["Erro"] = "Você não pode excluir o próprio usuário logado.";
            return RedirectToAction(nameof(Index));
        }

        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario != null)
        {
            usuario.Excluido = true;
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Usuário excluído com sucesso";
        }

        return RedirectToAction(nameof(Index));
    }
}