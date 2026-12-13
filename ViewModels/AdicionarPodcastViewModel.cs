using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarPodcastViewModel
{
    public int IdPodcast { get; set; }
    public string? CaminhoImagemAtual { get; set; }
    [Required(ErrorMessage = "Informe o nome do podcast.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(70, ErrorMessage = "A descrição deve ter no máximo 70 caracteres.")]
    public string? Descricao { get; set; }

    public string? Categoria { get; set; }

    public string? Apresentador { get; set; }

    public int? Episodio { get; set; }

    public int? Temporada { get; set; }

    [Display(Name = "Capa do podcast")]
    public IFormFile? Capa { get; set; }

    [Display(Name = "Arquivo de áudio")]
    public IFormFile? Audio { get; set; }
}