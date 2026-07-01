using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace kayitProject.Models
{
    [Table("Kayit")]
    public class Kayit
    {
        // veri tabanındaki bilgilere göre girildi
        public int Id { get; set; }

        [Required]
        public string AdSoyad { get; set; } = "";

        public string Telefon { get; set; } = "";

        public string? Telefon2 { get; set; }
        public string Cinsiyet { get; set; } = "";

        public string TcKimlik { get; set; } = "";

        public string PasaportNo { get; set; } = "";

        public string TurAdi { get; set; } = "";

        public DateTime TurTarihi { get; set; }

        public int TurGun { get; set; } 

        public string GrupHocasi { get; set; } = "";

        public string KayitIli { get; set; } = "";

        public string ReferansAdi { get; set; } = "";

        public string ReferansTel { get; set; } = "";

        public string OdaTipi { get; set; } = "";

        public int KisiSayisi { get; set; }

        public decimal Fiyat { get; set; }

        public bool HediyelikEsya { get; set; }

        public bool PasaportTeslim { get; set; }

        public bool HarcPulu { get; set; }

        public string Aciklama { get; set; } = "";
        public int? TurId { get; set; }

        public Tur? Tur { get; set; }

        public int? OdaId { get; set; }

        public Odalama? Oda { get; set; }
    }
}
