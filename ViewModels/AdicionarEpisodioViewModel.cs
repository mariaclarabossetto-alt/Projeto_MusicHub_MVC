using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarEpisodioViewModel
{
    public int IdEpisodio { get; set; }
    public string? CaminhoAudioAtual { get; set; }
    public string? CaminhoCapaAtual { get; set; }
    [Required(ErrorMessage = "Informe o título do episódio.")]
    [StringLength(100)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a descrição do episódio.")]
    [StringLength(500)]
    public string Descricao { get; set; } = string.Empty;

    public string? Convidado { get; set; }

    public string? Categoria { get; set; }

    public string? CaminhoCapa { get; set; }

    [Display(Name = "Capa")]
    public IFormFile? Capa { get; set; }

    [Display(Name = "Arquivo de áudio")]
    public IFormFile? Audio { get; set; }

    public int PodcastId { get; set; }
}