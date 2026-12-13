using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub.ViewModels;

public class EditarUsuarioViewModel
{
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    // Opcional na edição: se ficar em branco, mantém a senha atual
    [MinLength(9, ErrorMessage = "A senha deve possuir no mínimo 9 caracteres.")]
    public string? NovaSenha { get; set; }

    [Required(ErrorMessage = "Informe um número.")]
    [StringLength(20, ErrorMessage = "O número deve conter no máximo 20 caracteres.")]
    public string Celular { get; set; } = string.Empty;

    public string? CaminhoFotoAtual { get; set; }

    // Opcional na edição: se não enviar, mantém a foto atual
    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Selecione um tipo de usuário.")]
    public string TipoUsuario { get; set; } = string.Empty;
}