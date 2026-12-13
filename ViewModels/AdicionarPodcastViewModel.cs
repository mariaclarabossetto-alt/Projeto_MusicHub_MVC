using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class AdicionarPodcastViewModel
{
    [Required(ErrorMessage = "Informe o nome do podcast.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe uma descrição para o podcast.")]
    [StringLength(70, ErrorMessage = "A descrição deve ter no máximo 70 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Selecione uma categoria.")]
    public string? Categoria { get; set; }

    [Required(ErrorMessage = "Informe o nome do apresentador.")]
    public string? Apresentador { get; set; }

    [Required(ErrorMessage = "Informe o número do episódio.")]
    public int? Episodio { get; set; }

    public int? Temporada { get; set; }

    [Required(ErrorMessage = "Selecione a imagem de capa do podcast.")]
    [Display(Name = "Capa do podcast")]
    public IFormFile? Capa { get; set; }

    [Required(ErrorMessage = "Selecione o arquivo de áudio do episódio.")]
    [Display(Name = "Arquivo de áudio")]
    public IFormFile? Audio { get; set; }
}