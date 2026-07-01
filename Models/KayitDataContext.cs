using Microsoft.EntityFrameworkCore;

namespace kayitProject.Models
{
    public class KayitDataContext : DbContext
    {
        public KayitDataContext(DbContextOptions<KayitDataContext> options) : base(options)
        {
        }

        // KayitController.cs içerisinde bu (Kayitlar) adı çağrılır

        public DbSet<Kayit> Kayitlar { get; set; }

        public DbSet<Tur> Turlar { get; set; }

        public DbSet<Odalama> Odalar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Kayit>()
                .Property(x => x.Fiyat)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Kayit>()
                .HasOne(x => x.Tur)
                .WithMany(x => x.Kayitlar)
                .HasForeignKey(x => x.TurId);

            modelBuilder.Entity<Kayit>()
                .HasOne(x => x.Oda)
                .WithMany(x => x.Kayitlar)
                .HasForeignKey(x => x.OdaId);

            modelBuilder.Entity<Odalama>()
                .HasOne(x => x.Tur)
                .WithMany(x => x.Odalar)
                .HasForeignKey(x => x.TurId);


        }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<Odalama>().HasData(

        //        new Odalama
        //        {
        //            Id = 1,
        //            OdaNo = "101",
        //            TurAdi = "Kasım Umresi",
        //            Kapasite = 4
        //        },

        //        new Odalama
        //        {
        //            Id = 2,
        //            OdaNo = "102",
        //            TurAdi = "Kasım Umresi",
        //            Kapasite = 4
        //        },

        //        new Odalama
        //        {
        //            Id = 3,
        //            OdaNo = "201",
        //            TurAdi = "Aralık Umresi",
        //            Kapasite = 3
        //        }

        //    );
        //}
    }
}
