using System.Security.Claims;
using Projeto_MusicHub.Data;
using Projeto_MusicHub.Models;
using Projeto_MusicHub.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Projeto_MusicHub.Controllers
{
    public class LoginController : Controller
    {
        // Recebendo dependencias (registradas na program)
        // permite consultar e manipular os dados dos banco
        private readonly AppDbContext _context;

        // permite gerar e validar o hash das senhas
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Exibe a tela de login
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Recebe os daos enviados pelo formulário
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            // Verifica se os dados recebidos atendem as regras de validação
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // // mensgem temporária para testar o recebimento dos dados
            // ModelState.AddModelError("","Autenticação ainda não implementada");
            // return View(model);

            // procura no banco e compara com oq foi digitado e se o usuario foi excluido
            // se não encontrar nenhum usuário ou se estiver excluido -> retorna null
            Usuario usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos.");
                return View(model);
            }

            // Verifica se a senha informada corresponde ao hash armazenado
            // o método recebe 3 parâmetros
            var resultadoSenha = _passwordHasher.VerifyHashedPassword(
                usuario,        //Objeto que representa o usuário encontrado no banco.
                usuario.Senha,  //hash da senha armazenada no banco de dados
                model.Senha     //senha digitada pelo usuário no formulário de login
            );

            // Verifica se a senha está incorreta
            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos.");
                return View(model);
            }

            //verifica se a senha está correta, mas o hash precisa ser atualizado
            if (resultadoSenha == PasswordVerificationResult.Success)
            {
                //gera um novo hash da senha utilizando as configurações de segurança atuais.
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

                //salva o novo hash no banco de dados
                await _context.SaveChangesAsync();
            }

            // verifica se o usuario está cadastrado como administrador
            // verifica dentro da tabela de adm se o usuário possui registro
            // retorna true se existir pelo menos um registro que atende a condição informada
            bool administrador = await _context.Administrador.AnyAsync(a => a.IdAdmin == usuario.IdUsuario);

            bool aluno = await _context.Usuario.AnyAsync(a => a.IdUsuario == usuario.IdUsuario);

            string? tipoUsuario = administrador ? "Administrador" : aluno ? "Aluno" : null;

            // cria uma lista de claims as informações do usúario autenticado
            //  Claims -> são informações do usuário que permitem identificar controlar o acesso

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, tipoUsuario)
        };

            // Cria a indentidade do usuário utilizando as Claims
            // ClaimsIdentity -> como se fosse uma carteirinha de indentificação do usuário dentro so sistema
            // cookies -> informa que estamos utilizando o tipo de autenticação por cookies

            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // representar o usúario autenticado
            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            //Remove os cookies de autenticação
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // redireciona o usuário para a tela de login
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AcessoNegado()
        {
            return View();
        }

        public IActionResult Privacidade()
        {
            return View();
        }
    }

}