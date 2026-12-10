using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHub.Models;

namespace Projeto_MusicHub.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Albuns> Albuns { get; set; }

    public virtual DbSet<Artistas> Artistas { get; set; }

    public virtual DbSet<Autores> Autores { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<Episodios> Episodios { get; set; }

    public virtual DbSet<Feat> Feat { get; set; }

    public virtual DbSet<Musicas> Musicas { get; set; }

    public virtual DbSet<Playlists> Playlists { get; set; }

    public virtual DbSet<Podcasts> Podcasts { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__Administ__4C3F97F4BEDCDAC2");

            entity.Property(e => e.IdAdmin).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();

            entity.HasOne(d => d.IdAdminNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdAdmin)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrador_Usuario");
        });

        modelBuilder.Entity<Albuns>(entity =>
        {
            entity.HasKey(e => e.IdAlbuns).HasName("PK__Albuns__BB2175181D1EBDC3");

            entity.Property(e => e.IdAlbuns).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
            entity.Property(e => e.CaminhoImagem)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Genero)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdAlbuns)
                .UsingEntity<Dictionary<string, object>>(
                    "Albuns_Musicas",
                    r => r.HasOne<Musicas>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Albuns_Musicas_Musicas"),
                    l => l.HasOne<Albuns>().WithMany()
                        .HasForeignKey("IdAlbuns")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Albuns_Musicas_Albuns"),
                    j =>
                    {
                        j.HasKey("IdAlbuns", "IdMusica");
                    });
        });

        modelBuilder.Entity<Artistas>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__Artistas__0A2C19251D3A3627");

            entity.Property(e => e.IdArtista).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Genero)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomeAutor)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Autores>(entity =>
        {
            entity.HasKey(e => e.IdAutor).HasName("PK__Autores__DD33B0313DE470E2");

            entity.Property(e => e.IdAutor).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
            entity.Property(e => e.CaminhoImagem)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.NomeAutor)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasMany(d => d.IdEpisodio).WithMany(p => p.IdAutor)
                .UsingEntity<Dictionary<string, object>>(
                    "Autor_Episodios",
                    r => r.HasOne<Episodios>().WithMany()
                        .HasForeignKey("IdEpisodio")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Autor_Episodios_Episodios"),
                    l => l.HasOne<Autores>().WithMany()
                        .HasForeignKey("IdAutor")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Autor_Episodios_Autores"),
                    j =>
                    {
                        j.HasKey("IdAutor", "IdEpisodio");
                    });
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__Cliente__D5946642CED599BA");

            entity.Property(e => e.IdCliente).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();

            entity.HasOne(d => d.IdClienteNavigation).WithOne(p => p.Cliente)
                .HasForeignKey<Cliente>(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cliente_Usuario");

            entity.HasMany(d => d.IdPlaylist).WithMany(p => p.IdCliente)
                .UsingEntity<Dictionary<string, object>>(
                    "Cliente_Playlists",
                    r => r.HasOne<Playlists>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Cliente_Playlist_Playlists"),
                    l => l.HasOne<Cliente>().WithMany()
                        .HasForeignKey("IdCliente")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Cliente_Playlist_Clientes"),
                    j =>
                    {
                        j.HasKey("IdCliente", "IdPlaylist").HasName("PK_Cliente_Playlist");
                    });
        });

        modelBuilder.Entity<Episodios>(entity =>
        {
            entity.HasKey(e => e.IdEpisodio).HasName("PK__Episodio__4CD9329E36A88930");

            entity.Property(e => e.IdEpisodio).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
            entity.Property(e => e.CaminhoAudio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Categoria)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasMany(d => d.IdPodcast).WithMany(p => p.IdEpisodio)
                .UsingEntity<Dictionary<string, object>>(
                    "Episodios_Podcast",
                    r => r.HasOne<Podcasts>().WithMany()
                        .HasForeignKey("IdPodcast")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Episodios_Podcasts_Podcasts"),
                    l => l.HasOne<Episodios>().WithMany()
                        .HasForeignKey("IdEpisodio")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Episodios_Podcasts_Episodios"),
                    j =>
                    {
                        j.HasKey("IdEpisodio", "IdPodcast").HasName("PK_Episodios_Podcasts");
                    });
        });

        modelBuilder.Entity<Feat>(entity =>
        {
            entity.HasKey(e => e.IdFeat).HasName("PK__Feat__02E993922B474DB1");

            entity.Property(e => e.IdFeat).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Feat)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Feats_Artistas");
        });

        modelBuilder.Entity<Musicas>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musicas__F026ACA7F266FEDE");

            entity.Property(e => e.IdMusica).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
            entity.Property(e => e.CaminhoAudio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Compositor)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Genero)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gravadora)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NomeMusica)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Produtora)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdFeatNavigation).WithMany(p => p.Musicas)
                .HasForeignKey(d => d.IdFeat)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musicas_Feats");

            entity.HasMany(d => d.IdArtista).WithMany(p => p.IdMusica)
                .UsingEntity<Dictionary<string, object>>(
                    "Musicas_Artistas",
                    r => r.HasOne<Artistas>().WithMany()
                        .HasForeignKey("IdArtista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Musicas_Artistas_Artistas"),
                    l => l.HasOne<Musicas>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Musicas_Artistas_Musicas"),
                    j =>
                    {
                        j.HasKey("IdMusica", "IdArtista");
                    });
        });

        modelBuilder.Entity<Playlists>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23B685E9C6E");

            entity.Property(e => e.IdPlaylist).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
            entity.Property(e => e.CaminhoCapa)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Descricao)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasMany(d => d.IdEpisodio).WithMany(p => p.IdPlaylist)
                .UsingEntity<Dictionary<string, object>>(
                    "Playlists_Episodios",
                    r => r.HasOne<Episodios>().WithMany()
                        .HasForeignKey("IdEpisodio")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Playlists_Episodios_Episodios"),
                    l => l.HasOne<Playlists>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Playlists_Episodios_Playlists"),
                    j =>
                    {
                        j.HasKey("IdPlaylist", "IdEpisodio");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdPlaylist)
                .UsingEntity<Dictionary<string, object>>(
                    "Playlists_Musicas",
                    r => r.HasOne<Musicas>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Playlists_Musicas_Musicas"),
                    l => l.HasOne<Playlists>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Playlists_Musicas_Playlists"),
                    j =>
                    {
                        j.HasKey("IdPlaylist", "IdMusica");
                    });
        });

        modelBuilder.Entity<Podcasts>(entity =>
        {
            entity.HasKey(e => e.IdPodcast).HasName("PK__Podcasts__D7B8C535649D3BD4");

<<<<<<< HEAD
=======
            entity.Property(e => e.IdPodcast).HasDefaultValueSql("NEXT VALUE FOR dbo.SeqArtistas").ValueGeneratedOnAdd();
>>>>>>> 997dfd09cfa6213a4c72295dd12ed36b10ffd3cb
            entity.Property(e => e.CaminhoImagem)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF978EBF01ED");

            entity.HasIndex(e => e.Celular, "UQ__Usuario__0E9B6C3B5E6045E6").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534AE3356AF").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Excluido).HasDefaultValue(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
