using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarAlbumViewModel
{
    [Required(ErrorMessage = "Informe o nome do álbum.")]
    [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "Informe o gênero do álbum.")]
    [StringLength(80, ErrorMessage = "O gênero deve conter no máximo 80 caracteres.")]
    public string? Genero { get; set; }

    public IFormFile? Foto { get; set; }
}