
using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class EditarPerfilViewModel
{
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Insira um nome válido")]
    public string Nome { get; set;} = string.Empty;

    [EmailAddress(ErrorMessage = "Insira um e-mail válido!")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Insira um número de telefone válido!")]
    public string Celular { get; set; } = string.Empty;

    [MinLength(6, ErrorMessage = "A senha deve conter pelo menos 6 caracteres!")]
    public string SenhaAntiga { get; set; } = string.Empty;

    [MinLength(6, ErrorMessage = "A senha deve conter pelo menos 6 caracteres!")]
    public string NovaSenha { get; set; } = string.Empty;

    public string ConfirmarSenha { get; set; } = string.Empty;


    public string? CaminhoFoto { get; set; }

    public IFormFile? Foto { get; set; }

    public string TipoUsuario { get; set; } = string.Empty;


}