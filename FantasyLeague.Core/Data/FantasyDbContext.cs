using FantasyLeague.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Reflection.Emit;

namespace FantasyLeague.Core.Data
{
    public class FantasyDbContext : DbContext
    {
        public DbSet<Korisnik> Korisnici => Set<Korisnik>();
        public DbSet<Liga> Lige => Set<Liga>();
        public DbSet<Igrac> Igraci => Set<Igrac>();
        public DbSet<FantasyTim> FantasyTimovi => Set<FantasyTim>();
        public DbSet<SastavStavka> SastavStavke => Set<SastavStavka>();
        public DbSet<Kolo> Kola => Set<Kolo>();
        public DbSet<Ucinak> Ucinci => Set<Ucinak>();

        public FantasyDbContext() { }

        public FantasyDbContext(DbContextOptions<FantasyDbContext> options) : base(options) { }

        public static string PutanjaBaze
        {
            get
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "FantasyLeague");
                Directory.CreateDirectory(folder);
                return Path.Combine(folder, "fantasy.db");
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite($"Data Source={PutanjaBaze}");
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Korisnik>().HasIndex(k => k.KorisnickoIme).IsUnique();

            mb.Entity<Igrac>().Property(i => i.Cena).HasConversion<double>();
            mb.Entity<Liga>().Property(l => l.Budzet).HasConversion<double>();

            mb.Entity<FantasyTim>()
                .HasOne(t => t.Korisnik).WithMany(k => k.Timovi)
                .HasForeignKey(t => t.KorisnikId)
                .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<FantasyTim>()
                .HasOne(t => t.Liga).WithMany(l => l.Timovi)
                .HasForeignKey(t => t.LigaId)
                .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<SastavStavka>()
                .HasOne(s => s.FantasyTim).WithMany(t => t.Sastav)
                .HasForeignKey(s => s.FantasyTimId)
                .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<SastavStavka>()
                .HasOne(s => s.Igrac).WithMany(i => i.SastavStavke)
                .HasForeignKey(s => s.IgracId)
                .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<SastavStavka>()
                .HasIndex(s => new { s.FantasyTimId, s.IgracId }).IsUnique();

            mb.Entity<Ucinak>()
                .HasOne(u => u.Igrac).WithMany(i => i.Ucinci)
                .HasForeignKey(u => u.IgracId)
                .OnDelete(DeleteBehavior.Restrict);

            mb.Entity<Ucinak>()
                .HasOne(u => u.Kolo).WithMany(k => k.Ucinci)
                .HasForeignKey(u => u.KoloId)
                .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<Ucinak>()
                .HasIndex(u => new { u.IgracId, u.KoloId }).IsUnique();

            mb.Entity<Kolo>().HasIndex(k => k.Broj).IsUnique();
        }
    }
}