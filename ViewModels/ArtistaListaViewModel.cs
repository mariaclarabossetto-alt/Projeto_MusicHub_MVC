namespace Projeto_MusicHub.ViewModel;

public class ArtistaListaViewModel
{
    public int IdArtista { get; set; }
    public string NomeAutor { get; set; } = string.Empty;
    public string? CaminhoImagem { get; set; }
    public string? Genero { get; set; }
    public string? Descricao { get; set; }
    public int QuantidadeMusicas { get; set; }
}