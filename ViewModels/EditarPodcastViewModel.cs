using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class EditarPodcastViewModel
{
    public int IdPodcast { get; set; }

    [Required(ErrorMessage = "Informe o nome do podcast.")]
    [StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(70, ErrorMessage = "A descrição deve ter no máximo 70 caracteres.")]
    public string? Descricao { get; set; }

    public string? CaminhoCapaAtual { get; set; }

    // Opcional na edição (mantém a capa atual se não enviar outra)
    [Display(Name = "Capa do podcast")]
    public IFormFile? Capa { get; set; }
}