using Microsoft.EntityFrameworkCore;
using PustakaGo.Models;

namespace PustakaGo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Buku> Bukus { get; set; }
        public DbSet<Kategori> Kategoris { get; set; }
        public DbSet<Peminjaman> Peminjamans { get; set; }
        public DbSet<DetailPeminjaman> DetailPeminjamans { get; set; }
        public DbSet<Pengembalian> Pengembalians { get; set; }
        public DbSet<Denda> Dendas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(e => e.IdUser);

                entity.Property(e => e.IdUser)
                      .HasColumnName("id_user")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Nama).HasColumnName("nama").IsRequired();
                entity.Property(e => e.Email).HasColumnName("email").IsRequired();
                entity.Property(e => e.Username).HasColumnName("username").IsRequired();
                entity.Property(e => e.Password).HasColumnName("password").IsRequired();
                entity.Property(e => e.Role).HasColumnName("role").IsRequired();

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime");
            });

            modelBuilder.Entity<Kategori>(entity =>
            {
                entity.ToTable("kategori");

                entity.HasKey(e => e.IdKategori);

                entity.Property(e => e.IdKategori).HasColumnName("id_kategori");
                entity.Property(e => e.NamaKategori).HasColumnName("nama_kategori");
            });

            modelBuilder.Entity<Buku>(entity =>
            {
                entity.ToTable("buku");

                entity.HasKey(e => e.IdBuku);

                entity.Property(e => e.IdBuku).HasColumnName("id_buku");
                entity.Property(e => e.Judul).HasColumnName("judul");
                entity.Property(e => e.Penulis).HasColumnName("penulis");
                entity.Property(e => e.Penerbit).HasColumnName("penerbit");
                entity.Property(e => e.TahunTerbit).HasColumnName("tahun_terbit");
                entity.Property(e => e.Stok).HasColumnName("stok");
                entity.Property(e => e.IdKategori).HasColumnName("id_kategori");
                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime");
                entity.Property(e => e.Cover).HasColumnName("cover");
                entity.Property(e => e.KodeBuku).HasColumnName("kode_buku");

                entity.HasOne(e => e.Kategori)
                      .WithMany(k => k.Bukus)
                      .HasForeignKey(e => e.IdKategori);
            });

            modelBuilder.Entity<Peminjaman>(entity =>
            {
                entity.ToTable("peminjaman");

                entity.HasKey(e => e.IdPeminjaman);

                entity.Property(e => e.IdPeminjaman).HasColumnName("id_peminjaman");
                entity.Property(e => e.IdUser).HasColumnName("id_user");
                entity.Property(e => e.TanggalPinjam)
                      .HasColumnName("tanggal_pinjam")
                      .HasColumnType("datetime");

                entity.Property(e => e.TanggalKembali)
                      .HasColumnName("tanggal_kembali")
                      .HasColumnType("datetime");

                entity.Property(e => e.BatasKembali)
                      .HasColumnName("batas_kembali")
                      .HasColumnType("datetime");

                entity.Property(e => e.Status).HasColumnName("status");

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime");

                entity.HasOne(e => e.User)
                      .WithMany(u => u.Peminjamans)
                      .HasForeignKey(e => e.IdUser);
            });

            modelBuilder.Entity<DetailPeminjaman>(entity =>
            {
                entity.ToTable("detail_peminjaman");

                entity.HasKey(e => e.IdDetail);

                entity.Property(e => e.IdDetail).HasColumnName("id_detail");
                entity.Property(e => e.IdPeminjaman).HasColumnName("id_peminjaman");
                entity.Property(e => e.IdBuku).HasColumnName("id_buku");
                entity.Property(e => e.Jumlah).HasColumnName("jumlah");

                entity.HasOne(e => e.Peminjaman)
                      .WithMany(p => p.DetailPeminjamans)
                      .HasForeignKey(e => e.IdPeminjaman);

                entity.HasOne(e => e.Buku)
                      .WithMany(b => b.DetailPeminjamans)
                      .HasForeignKey(e => e.IdBuku);
            });

            modelBuilder.Entity<Pengembalian>(entity =>
            {
                entity.ToTable("pengembalian");

                entity.HasKey(e => e.IdPengembalian);

                entity.Property(e => e.IdPengembalian).HasColumnName("id_pengembalian");
                entity.Property(e => e.IdPeminjaman).HasColumnName("id_peminjaman");

                entity.Property(e => e.TanggalDikembalikan)
                      .HasColumnName("tanggal_dikembalikan")
                      .HasColumnType("datetime");

                entity.Property(e => e.Denda)
                      .HasColumnName("denda")
                      .HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Peminjaman)
                      .WithOne(p => p.Pengembalian)
                      .HasForeignKey<Pengembalian>(e => e.IdPeminjaman);
            });

            modelBuilder.Entity<Denda>(entity =>
            {
                entity.ToTable("denda");

                entity.HasKey(e => e.IdDenda);

                entity.Property(e => e.IdDenda).HasColumnName("id_denda");
                entity.Property(e => e.IdPengembalian).HasColumnName("id_pengembalian");
                entity.Property(e => e.JenisDenda).HasColumnName("jenis_denda");

                entity.Property(e => e.Nominal)
                      .HasColumnName("nominal")
                      .HasColumnType("decimal(18,2)");

                entity.Property(e => e.StatusBayar).HasColumnName("status_bayar");

                entity.Property(e => e.TanggalBayar)
                      .HasColumnName("tanggal_bayar")
                      .HasColumnType("datetime");

                entity.Property(e => e.CreatedAt)
                      .HasColumnName("created_at")
                      .HasColumnType("datetime");

                entity.HasOne(e => e.Pengembalian)
                      .WithMany(p => p.Dendas)
                      .HasForeignKey(e => e.IdPengembalian);
            });
        }
    }
}