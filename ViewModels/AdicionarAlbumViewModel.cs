using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarAlbumViewModel
{
    [Required(ErrorMessage = "")]
    [StringLength(200)]
    public string Nome { get; set; } = null!;

    [Required(ErrorMessage = "")]
    [StringLength(80)]
    public string? Genero { get; set; }

    public IFormFile? Foto { get; set; }
}