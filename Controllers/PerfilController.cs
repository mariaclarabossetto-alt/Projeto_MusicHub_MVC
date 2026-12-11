
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Cryptography;
using System.Text;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub_MVC.ViewModels;
using Microsoft.IdentityModel.Tokens;

namespace Projeto_MusicHub_MVC;

public class PerfilController : Controller
{
    private readonly AppDbContext _context;

    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public PerfilController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher, IWebHostEnvironment environment)
    {
        _context = context;
        _passwordHasher = passwordHasher;
       _environment = environment;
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

        model.CaminhoFoto = usuario.CaminhoFoto;

        var emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

        if(emailExiste)
        {
            ModelState.AddModelError("Email", "Esse email já está cadastrado.");
        }

        if(model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = {".jpg", ".jpeg", ".png", ".webp"};

            if(!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido.");
            }
        }

        if(!model.SenhaAntiga.IsNullOrEmpty() && !model.NovaSenha.IsNullOrEmpty() && !model.ConfirmarSenha.IsNullOrEmpty())
       { 
        model.SenhaAntiga = _passwordHasher.HashPassword(usuario, model.SenhaAntiga);
        
        if(!string.Equals(model.SenhaAntiga, usuario.Senha, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("SenhaAntiga", "Senha incorreta!");
                return View(model);
            }
        
        if(!string.Equals(model.NovaSenha, model.SenhaAntiga, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("ConfirmarSenha", "Insira a mesma senha");
                return View(model);
            }
        model.NovaSenha = _passwordHasher.HashPassword(usuario, model.NovaSenha);
        if(string.Equals(model.NovaSenha, model.SenhaAntiga, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("NovaSenha", "Use uma senha diferente da antiga");
                return View(model);
            }
        usuario.Senha = model.NovaSenha;
        
        

    }




        if(!ModelState.IsValid)
        {
            return View(model);
        }

        usuario.Nome = model.Nome;
        usuario.Email = model.Email;
        usuario.Celular = model.Celular;

        if(model.Foto != null)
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

        


        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário atualizado com sucesso.";

        return RedirectToAction("Index", "Home");

    }


            private static string GerarHash(string senha)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
            return Convert.ToHexString(bytes);
        }

        private static bool VerificarSenha(string senhaDigitada, string hashSalvo)
        {
            string hashDigitado = GerarHash(senhaDigitada);
            return string.Equals(hashDigitado, hashSalvo, StringComparison.OrdinalIgnoreCase);
        }

    
    
}

