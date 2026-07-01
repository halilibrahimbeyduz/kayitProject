namespace kayitProject.Models
{
    public class EvrakTakip
    {
        public int Id { get; set; }

        public bool HediyelikEsya { get; set; }

        public bool Pasaport { get; set; }

        public bool HarcPulu { get; set; }

        public int KayitId { get; set; }

        public Kayit Kayit { get; set; }
    }
}
