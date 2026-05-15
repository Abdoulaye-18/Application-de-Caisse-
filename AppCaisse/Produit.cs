namespace AppCaisse
{
    // ╔══════════════════════════════════════════════════════╗
    //   CLASSE Produit — implémente l'interface IProduit
    //   Ajout d'une propriété "ImagePath" pour les cartes
    // ╚══════════════════════════════════════════════════════╝
    public class Produit : IProduit
    {
        public int     Id        { get; set; }
        public string  Nom       { get; set; }
        public decimal Prix      { get; set; }
        public string  Categorie { get; set; }
        public string  Emoji     { get; set; }

        // Chemin vers l'image du produit (ex: "images\Yassa.jpg")
        public string  ImagePath { get; set; }

        public Produit(int id, string nom, decimal prix, string categorie, string emoji, string imagePath = "")
        {
            Id        = id;
            Nom       = nom;
            Prix      = prix;
            Categorie = categorie;
            Emoji     = emoji;
            ImagePath = imagePath;
        }

        public string Afficher()
        {
            return $"{Nom} - {Prix:N0} FCFA";
        }

        public decimal CalculerTotal(int quantite)
        {
            return Prix * quantite;
        }
    }
}
