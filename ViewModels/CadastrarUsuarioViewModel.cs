using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub.ViewModels;

public class CadastrarUsuarioViewModel
{
    public int IdUsuario { get; set; }
    public string? CaminhoFotoAtual { get; set; }
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome {get; set;} = null!;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    [StringLength(100)]
    public string Email {get; set;} = null!;

    [MinLength(9, ErrorMessage = "A senha deve possuir no mínimo 9 caracteres.")]
    public string Senha {get; set;} = null!;

    [Required(ErrorMessage = "Informe um número.")]
    [StringLength(20, ErrorMessage = "O número deve conter pelo menos 20 caracteres.")]
    public string Celular {get; set;} = null!;

    public IFormFile? Foto {get; set;}

    [Required(ErrorMessage = "Selecione um tipo de usuário.")]
    public string TipoUsuario {get; set;} = null!;
}