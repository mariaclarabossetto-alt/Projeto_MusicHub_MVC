using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Projeto_MusicHub_MVC.ViewModels
{
    public class AdicionarMusicaViewModel
    {
        internal int versao;

        [Required(ErrorMessage = "Informe o título da música.")]
        [StringLength(100)]
        public string NomeMusica { get; set; } = string.Empty;
        [Required(ErrorMessage = "Informe a versão.")]
        public string Versao { get; set; } = string.Empty;
        [Required(ErrorMessage = "Selecione o artista principal.")]
        public int IdArtistaPrincipal { get; set; }
        public string ArtistasParticipantes { get; set; } = string.Empty;
        public int? IdAlbum { get; set; }
        [StringLength(100)]
        public string Genero { get; set; } = string.Empty;
        [StringLength(100)]
        public string Compositor { get; set; } = string.Empty;
        [StringLength(100)]
        public string Produtora { get; set; } = string.Empty;
        [StringLength(100)]
        public string Gravadora { get; set; } = string.Empty;
        public DateTime? DataLancamento { get; set; }
        public string Visibilidade { get; set; } = string.Empty;
        public bool ConteudoExplicito { get; set; }
        [Required(ErrorMessage = "Selecione o arquivo de áudio.")]
        public IFormFile? ArquivoAudio { get; set; }

        // Propriedades para os dropdowns
        public IEnumerable<SelectListItem> Artistas { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Albuns { get; set; } = new List<SelectListItem>();
    }
}