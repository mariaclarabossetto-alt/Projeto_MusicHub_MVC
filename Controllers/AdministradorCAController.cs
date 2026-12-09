using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHub.Data;
using Microsoft.AspNetCore.Identity;
using Projeto_MusicHub.Models;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.ViewModel;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;

namespace Projeto_MusicHub.Controllers;

[Authorize(Roles = "Administrador")]
public class AdministradorCAController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public AdministradorCAController(
        AppDbContext context,
        IWebHostEnvironment environment
    )
    {
        _context = context;
        _environment = environment;
    }

    //carega os artistas cadastrados no banco de dados
    //ViewBag -> utiliza tipagem dinamica, permitindo criar e acessar as propriedades 

    private async Task CarregarArtistas()
    {
        ViewBag.Artistas = await _context.Artistas
        .OrderBy(c => c.NomeAutor)
        .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> CadastrarArtistas()
    {
        //carrega os artistas cadastrados
        await CarregarArtistas();

        //retorna a view como uma view model vazia
        //por boas praticas é legal retornar a view model para garantir que o model seja inicializado
        //instanciando o objeto CadastrarUsuarioViewModel
        return View(new CadastrarArtistaViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarArtistaViewModel model)
    {
        if(model.Genero != null)
        {
            return View(CadastrarArtistas);
        }
        else
        {
            ModelState.AddModelError("Genero", "Informe pelo menos 1 gênero musical.");
        }

        if(model.NomeAutor != null)
        {
            return View(CadastrarArtistas);
        }
        else
        {
            ModelState.AddModelError("NomeAutor", "Informe o nome do artista(s).");
        }

        if(model.Descricao != null)
        {
            return View(CadastrarArtistas);
        }
        else
        {
            ModelState.AddModelError("Descricao", "Informe uma descrição sobre o artista.");
        }


        //Verifica a extenção da imagem
        if (model.Foto != null)
        {
            //Obtem a extenção do arquivo e converte para letras minusculas
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            //Verifica se não existe a extensão no caminho da foto incluida
            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválida");

            }
        }

        // Verifica se existem erros de validação
        if (!ModelState.IsValid)
        {
            //Temos que carregar os artistas novamente, pois o viewbag não mantém os dados entre as requisições
            //Para preencher o select novamente, precisamos chama CarregarCurso()
            await CarregarArtistas();
            return View(model);
        }

        Artistas artista = new Artistas
        {
            NomeAutor = model.NomeAutor!,
            Descricao = model.Descricao,
            Genero = model.Genero
        };

        if (model.Foto != null)
        {
            //Define a pasta onde as fotos seram armazenadas.
            //_environment.WebRootPath -> retorna o caminho físico da pasta wwwrooot.
            // Path.Combine -> combina as partes do caminho, utilizando separadores do sistema operacional.
            //"imgs","usuarios" -> são as subpastas onde as imagens serão armazenadas.
            // wwwroot/imgs/usuarios
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            //Cria a pasta caso ela não exista
            Directory.CreateDirectory(pasta);

            // Obtem a extensão da imagem (que já validamos antes)
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            // ex: 123456.png
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;

            // monta o caminho completo do arquio
            var caminho = Path.Combine(pasta, nomeArquivo);

            //Salva a imagem
            // FileStream: Classe utilizada para realizar operações de leitura e escrita em arquivos
            // FileMode.Create: cria um novo arquivo sobreescreve um arquivo existente
            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                // CopyToAsync(stream): copia o conteudo da foto que o usuario enviou (model.Foto) enviando para o arquivo.
                await model.Foto.CopyToAsync(stream);
            }

            //Define o caminho da foto no banco de dados
            artista.CaminhoImagem = "/imgs/usuarios/" + nomeArquivo;

        }

        //Adiciona o usuario ao contexo
        _context.Artistas.Add(artista);

        //Salva o usuário e seu respectivo perfil (adm ou aluno)
        await _context.SaveChangesAsync();

        //Armazena uma mensagem temporaria de sucesso
        //Podemos estilizar depois
        TempData["Sucesso"] = "Artista cadastrado com sucesso";

        return RedirectToAction("CadastarArtistas");

    }
}