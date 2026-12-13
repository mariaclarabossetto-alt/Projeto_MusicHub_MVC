using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHub_MVC.ViewModels;

public class EditarEpisodioViewModel
{
    public int IdEpisodio { get; set; }

    [Required(ErrorMessage = "Informe o título do episódio.")]
    [StringLength(100)]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a descrição do episódio.")]
    [StringLength(500)]
    public string Descricao { get; set; } = string.Empty;

    public string? Convidado { get; set; }

    public string? Categoria { get; set; }

    public string? CaminhoCapaAtual { get; set; }

    public string? CaminhoAudioAtual { get; set; }

    // Opcionais na edição (mantêm os arquivos atuais se não enviar novos)
    [Display(Name = "Capa")]
    public IFormFile? Capa { get; set; }

    [Display(Name = "Arquivo de áudio")]
    public IFormFile? Audio { get; set; }

    [Required(ErrorMessage = "Selecione um podcast.")]
    public int PodcastId { get; set; }
}