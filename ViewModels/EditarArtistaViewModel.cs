using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub.ViewModel;

public class EditarArtistaViewModel
{
    public int IdArtista { get; set; }

    [Required(ErrorMessage = "Informe o nome do artista(s).")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string NomeAutor { get; set; } = string.Empty;

    public string? CaminhoImagemAtual { get; set; }

    // Opcional na edição (mantém a foto atual se não enviar outra)
    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Informe pelo menos 1 gênero musical.")]
    [StringLength(100, ErrorMessage = "O gênero deve ter no máximo 100 caracteres.")]
    public string Genero { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe uma descrição sobre o artista.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string Descricao { get; set; } = string.Empty;
}