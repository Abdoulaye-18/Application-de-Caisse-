using System.Collections.Generic;
using System.Linq;

namespace AppCaisse
{
    // ╔══════════════════════════════════════════════════════╗
    //   CLASSE STATIQUE GestionStock
    //   Contient toutes les données : catalogue + panier
    //   Les images sont dans le dossier "images\" du projet
    // ╚══════════════════════════════════════════════════════╝
    public static class GestionStock
    {
        // Liste statique de tous les produits
        public static List<Produit> Catalogue { get; private set; }

        // Liste statique du panier en cours
        public static List<LignePanier> Panier { get; private set; } = new List<LignePanier>();

        // Compteur d'ID automatique
        private static int _nextId = 1;

        // Numéro de facture auto-incrémenté
        public static int NumFacture { get; private set; } = 1001;

        // Constructeur statique — remplit le catalogue au démarrage
        static GestionStock()
        {
            // Les chemins d'images sont relatifs à l'exe (dossier images\)
            Catalogue = new List<Produit>
            {
                // ── Plats ──────────────────────────────────────────
                new Produit(_nextId++, "Thiebou Djeun", 2500, "Plats", "🍚", @"images\Thiebou_Djeun.jpg"),
                new Produit(_nextId++, "Poulet Yassa",  2800, "Plats", "🍗", @"images\Yassa.jpg"),
                new Produit(_nextId++, "Maafe",         2200, "Plats", "🥘", @"images\Mafe.jpg"),
                new Produit(_nextId++, "Domoda",        2300, "Plats", "🍲", @"images\Domoda.jpg"),
                new Produit(_nextId++, "Couscous",      2000, "Plats", "🫕", @"images\Couscous.jpg"),
                new Produit(_nextId++, "Vermicelle",    1800, "Plats", "🍜", @"images\Vermicelle.jpg"),
                new Produit(_nextId++, "Thiaf",         2600, "Plats", "🐟", @"images\Thiaf.jpg"),

                // ── Boissons ───────────────────────────────────────
                new Produit(_nextId++, "Boissons",      500,  "Boissons", "🥤", @"images\Boissons.jpg"),
                new Produit(_nextId++, "Jus Naturel",   700,  "Boissons", "🧃", @"images\Jus.jpg"),

                // ── Desserts ───────────────────────────────────────
                new Produit(_nextId++, "Dessert",       800,  "Desserts", "🍮", @"images\Dessert.jpg"),
                new Produit(_nextId++, "Fruits",        600,  "Desserts", "🍎", @"images\Fruits.jpg"),
            };
        }

        // ── Méthodes Panier ────────────────────────────────────

        public static void AjouterAuPanier(Produit p)
        {
            var ligne = Panier.FirstOrDefault(l => l.Produit.Id == p.Id);
            if (ligne != null)
                ligne.Quantite++;
            else
                Panier.Add(new LignePanier(p, 1));
        }

        public static void SupprimerDuPanier(int produitId)
        {
            var ligne = Panier.FirstOrDefault(l => l.Produit.Id == produitId);
            if (ligne != null) Panier.Remove(ligne);
        }

        public static void ViderPanier() => Panier.Clear();

        public static decimal Total() => Panier.Sum(l => l.SousTotal);

        // ── Méthodes Catalogue ─────────────────────────────────

        public static void AjouterProduit(Produit p)
        {
            p.Id = _nextId++;
            Catalogue.Add(p);
        }

        public static bool SupprimerProduit(int id)
        {
            var p = Catalogue.FirstOrDefault(x => x.Id == id);
            if (p != null) { Catalogue.Remove(p); return true; }
            return false;
        }

        public static int ProchainNumFacture() => NumFacture++;
    }
}
