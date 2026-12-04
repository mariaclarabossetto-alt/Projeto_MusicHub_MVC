using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;


public class AdicionarEpisodioViewModel
{
    [Required(ErrorMessage = "Informe o título do episódio.")]
    [StringLength(100)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a descrição do episódio.")]
    [StringLength(500)]
    public string Descricao { get; set; } = string.Empty;

    public string? Convidado { get; set; }

    public string Categoria { get; set; } = string.Empty;

    public IFormFile? Capa { get; set; }

    public IFormFile? Audio { get; set; }
    public string? PodcastId { get; internal set; }
}