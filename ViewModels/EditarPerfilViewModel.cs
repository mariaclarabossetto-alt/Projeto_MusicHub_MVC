
using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class EditarPerfilViewModel
{
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Insira um nome válido")]
    public string Nome { get; set;} = null!;

    [EmailAddress(ErrorMessage = "Insira um e-mail válido!")]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [StringLength(20, ErrorMessage = "Insira um número de telefone válido!")]
    public string Celular { get; set; } = null!;


    public string SenhaAntiga { get; set; } = null!;


    public string NovaSenha { get; set; } = null!;

    
    public string ConfirmarSenha { get; set; } = null!;


    public string? CaminhoFoto { get; set; }

    public IFormFile? Foto { get; set; }

    public string TipoUsuario { get; set; } = string.Empty;


}