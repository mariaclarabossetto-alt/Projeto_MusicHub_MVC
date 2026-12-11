using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Projeto_MusicHub.ViewModels
{
    public class EditarMusicaViewModel
    {
        public int IdMusica { get; set; }

        [Required(ErrorMessage = "Informe o título da música.")]
        [StringLength(100)]
        public string NomeMusica { get; set; } = string.Empty;

        public string? Versao { get; set; }

        [Required(ErrorMessage = "Selecione o artista principal.")]
        public int IdArtistaPrincipal { get; set; }

        public string? ArtistasParticipantes { get; set; }

        public int? IdAlbum { get; set; }

        [StringLength(100)]
        public string? Genero { get; set; }

        [StringLength(100)]
        public string? Compositor { get; set; }

        [StringLength(100)]
        public string? Produtora { get; set; }

        [StringLength(100)]
        public string? Gravadora { get; set; }

        public DateTime? DataLancamento { get; set; }

        public string? Visibilidade { get; set; }

        public bool ConteudoExplicito { get; set; }

        public string? CaminhoAudioAtual { get; set; }

        // Opcional na edição
        public IFormFile? ArquivoAudio { get; set; }

        public IEnumerable<SelectListItem> Artistas { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Albuns { get; set; } = new List<SelectListItem>();
    }
}