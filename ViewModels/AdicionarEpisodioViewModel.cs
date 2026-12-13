using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarEpisodioViewModel
{
    [Required(ErrorMessage = "Informe o título do episódio.")]
    [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a descrição do episódio.")]
    [StringLength(70, ErrorMessage = "A descrição deve ter no máximo 70 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    public string? Convidado { get; set; }

    [Required(ErrorMessage = "Informe a categoria do episódio.")]
    public string? Categoria { get; set; }

    public string? CaminhoCapa { get; set; }

    [Required(ErrorMessage = "Selecione a imagem de capa do episódio.")]
    [Display(Name = "Capa")]
    public IFormFile? Capa { get; set; }

    [Required(ErrorMessage = "Selecione o arquivo de áudio do episódio.")]
    [Display(Name = "Arquivo de áudio")]
    public IFormFile? Audio { get; set; }

    [Required(ErrorMessage = "Selecione um podcast.")]
    public int? PodcastId { get; set; }
}