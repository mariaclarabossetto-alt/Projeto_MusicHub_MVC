namespace Projeto_MusicHub_MVC.ViewModels;

public class UsuarioListaViewModel
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;
    public string? CaminhoFoto { get; set; }
    public string Perfil { get; set; } = string.Empty;
    public DateTime? DataCadastro { get; set; }
}