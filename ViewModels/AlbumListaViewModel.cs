namespace Projeto_MusicHub_MVC.ViewModels;

public class AlbumListaViewModel
{
    public int IdAlbuns { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? CaminhoImagem { get; set; }
    public string ArtistaPrincipal { get; set; } = string.Empty;
    public string? Genero { get; set; }
    public DateOnly? DataCriacao { get; set; }
    public int QuantidadeMusicas { get; set; }
}