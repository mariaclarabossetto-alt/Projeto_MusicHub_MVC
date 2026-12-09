using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub.ViewModel;

public class CadastrarArtistaViewModel
{
    [Required(ErrorMessage = "Informe o nome do artista(s).")]
    [StringLength(100)]
    public string NomeAutor { get; set; } = string.Empty;

    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Informe pelo menos 1 gênero musical.")]
    public string Genero { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe uma descrição sobre o artista.")]
    public string Descricao { get; set; } = string.Empty;

}