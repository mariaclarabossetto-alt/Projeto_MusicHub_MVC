using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarAlbumViewModel
{
    public int IdAlbuns { get; set; }
    [Required(ErrorMessage = "Informe o nome do álbum.")]
    [StringLength(200)]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe o gênero musical.")]
    [StringLength(80)]
    public string? Genero { get; set; }

    public IFormFile? Foto { get; set; }

    public List<int> IdArtistas { get; set; } = new();

    public List<int> IdMusicas { get; set; } = new();
}
