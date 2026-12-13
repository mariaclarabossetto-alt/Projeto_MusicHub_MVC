using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class EditarAlbumViewModel
{
    public int IdAlbuns { get; set; }

    [Required(ErrorMessage = "Informe o nome do álbum.")]
    [StringLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o gênero musical.")]
    [StringLength(80)]
    public string? Genero { get; set; }

    public string? CaminhoImagemAtual { get; set; }

    // Opcional na edição (mantém a capa atual se não enviar outra)
    public IFormFile? Foto { get; set; }

    public List<int> IdArtistas { get; set; } = new();

    public List<int> IdMusicas { get; set; } = new();
}