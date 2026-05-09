namespace RestoManager_X.Models.RestosModel
{
    public class Avis
    {
        public int CodeAvis { get; set; }
        public string NomPersonne { get; set; }
        public int Note { get; set; }
        public string? Commentaire { get; set; }
        public int NumResto { get; set; }

        public Restaurant? LeResto { get; set; }
    }
}
