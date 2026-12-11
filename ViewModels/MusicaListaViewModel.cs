namespace Projeto_MusicHub_MVC.ViewModels;

public class MusicaListaViewModel
{
    public int IdMusica { get; set; }
    public string NomeMusica { get; set; } = string.Empty;
    public string ArtistaPrincipal { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public string? Genero { get; set; }
    public DateOnly? DataLancamento { get; set; }
    public bool ConteudoExplicito { get; set; }
    public string? CaminhoAudio { get; set; }
}