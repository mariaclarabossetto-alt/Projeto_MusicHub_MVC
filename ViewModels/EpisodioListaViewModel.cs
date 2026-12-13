namespace Projeto_MusicHub_MVC.ViewModels;

public class EpisodioListaViewModel
{
    public int IdEpisodio { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Podcast { get; set; } = string.Empty;
    public string? Categoria { get; set; }
    public string? CaminhoImagem { get; set; }
    public string? CaminhoAudio { get; set; }
    public DateOnly? DataCriacao { get; set; }
}