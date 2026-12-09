using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub.ViewModels;

public class CadastrarUsuarioViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome {get; set;} = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    [StringLength(100)]
    public string Email {get; set;} = string.Empty;

    [Required(ErrorMessage = "Informe uma senha.")]
    [MinLength(9, ErrorMessage = "A senha deve possuir no mínimo 9 caracteres.")]
    public string Senha {get; set;} = string.Empty;

    [StringLength(20)]
    public string Celular {get; set;} = string.Empty;

    public IFormFile? Foto {get; set;}

    [Required(ErrorMessage = "Selecione um tipo de usuário.")]
    public string TipoUsuario {get; set;} = string.Empty;
}