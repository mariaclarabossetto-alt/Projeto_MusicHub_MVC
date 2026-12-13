namespace Projeto_MusicHub_MVC.ViewModels;

public class PodcastListaViewModel
{
    public int IdPodcast { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? CaminhoImagem { get; set; }
    public DateOnly? DataCriacao { get; set; }
    public int QuantidadeEpisodios { get; set; }
}