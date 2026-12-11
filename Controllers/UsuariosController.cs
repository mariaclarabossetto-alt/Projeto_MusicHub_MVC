using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Data;
using Projeto_MusicHub_MVC.ViewModels;

namespace Projeto_MusicHub_MVC.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string? busca)
        {
            var query = _context.Usuario.AsNoTracking().Where(u => u.Excluido != true);
            if (!string.IsNullOrWhiteSpace(busca))
            {
                query = query.Where(u => u.Nome.Contains(busca) || u.Email.Contains(busca));
            }
            var usuarios = await query
                .OrderBy(u => u.Nome)
                .Select(u => new UsuarioListaViewModel
                {
                    IdUsuario = u.IdUsuario,
                    Nome = u.Nome,
                    Email = u.Email,
                    Celular = u.Celular,
                    CaminhoFoto = u.CaminhoFoto,
                    DataCadastro = u.DataCadastro,
                    Perfil = u.Administrador != null ? "Administrador" :
                        u.Cliente != null ? "Cliente" : "Usuário"
                })
                .ToListAsync();
            ViewBag.Busca = busca;
            return View(usuarios);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);
            if (usuario != null)
            {
                usuario.Excluido = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}