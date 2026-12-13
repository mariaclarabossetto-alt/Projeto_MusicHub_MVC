using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC;

[Authorize]
public class PerfilController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public PerfilController(
        AppDbContext context,
        IPasswordHasher<Usuario> passwordHasher,
        IWebHostEnvironment environment)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _environment = environment;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario))
            return Unauthorized();

        var usuario = await _context.Usuario
            .Include(u => u.Cliente)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if (usuario == null)
            return NotFound();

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
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(EditarPerfilViewModel model)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int idUsuario))
            return Unauthorized();

        var usuario = await _context.Usuario
            .Include(u => u.Cliente)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

        if (usuario == null)
            return NotFound();

        model.TipoUsuario = usuario.Administrador != null ? "Administrador" : "Cliente";
        model.CaminhoFoto = usuario.CaminhoFoto;

        
        var emailNormalizado = model.Email?.Trim().ToLower();
        if (!string.IsNullOrEmpty(emailNormalizado) && emailNormalizado != usuario.Email.ToLower())
        {
            var emailExiste = await _context.Usuario
                .AnyAsync(u => u.Email.ToLower() == emailNormalizado && u.IdUsuario != idUsuario);

            if (emailExiste)
                ModelState.AddModelError(nameof(model.Email), "Esse email já está cadastrado.");
        }

        
        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
            string[] extensoesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];

            if (!extensoesPermitidas.Contains(extensao))
                ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Use JPG, PNG ou WEBP.");
        }

        
        bool preencheuAlgumCampoSenha =
            !string.IsNullOrWhiteSpace(model.SenhaAntiga) ||
            !string.IsNullOrWhiteSpace(model.NovaSenha) ||
            !string.IsNullOrWhiteSpace(model.ConfirmarSenha);

        if (preencheuAlgumCampoSenha)
        {
            if (string.IsNullOrWhiteSpace(model.SenhaAntiga))
                ModelState.AddModelError(nameof(model.SenhaAntiga), "Informe a senha antiga.");

            if (string.IsNullOrWhiteSpace(model.NovaSenha))
                ModelState.AddModelError(nameof(model.NovaSenha), "Informe a nova senha.");

            if (string.IsNullOrWhiteSpace(model.ConfirmarSenha))
                ModelState.AddModelError(nameof(model.ConfirmarSenha), "Confirme a nova senha.");
            else if (model.NovaSenha != model.ConfirmarSenha)
                ModelState.AddModelError(nameof(model.ConfirmarSenha), "A confirmação não confere com a nova senha.");

            if (!string.IsNullOrWhiteSpace(model.SenhaAntiga) && !string.IsNullOrWhiteSpace(model.NovaSenha))
            {
                var verificacao = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, model.SenhaAntiga);

                if (verificacao == PasswordVerificationResult.Failed)
                    ModelState.AddModelError(nameof(model.SenhaAntiga), "Senha incorreta!");
                else if (model.NovaSenha == model.SenhaAntiga)
                    ModelState.AddModelError(nameof(model.NovaSenha), "Use uma senha diferente da antiga.");
            }
        }

        if (!ModelState.IsValid)
            return View(model);

        
        usuario.Nome = model.Nome.Trim();
        usuario.Email = model.Email.Trim();
        usuario.Celular = model.Celular;

        if (preencheuAlgumCampoSenha && !string.IsNullOrWhiteSpace(model.NovaSenha))
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.NovaSenha);
        }

        if (model.Foto != null)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");
            Directory.CreateDirectory(pasta);

            // Remove a foto antiga se existir
            if (!string.IsNullOrEmpty(usuario.CaminhoFoto))
            {
                var caminhoAntigo = Path.Combine(_environment.WebRootPath, usuario.CaminhoFoto.TrimStart('/'));
                if (System.IO.File.Exists(caminhoAntigo))
                    System.IO.File.Delete(caminhoAntigo);
            }

            var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();
            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var caminhoNovo = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminhoNovo, FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

            usuario.CaminhoFoto = $"/imgs/usuarios/{nomeArquivo}";
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário atualizado com sucesso.";
        return RedirectToAction("Index", "Home");
    }
}
