namespace AppCaisse
{
    // ╔══════════════════════════════════════════════════════╗
    //   CLASSE LignePanier
    //
    //   Représente une ligne dans le panier du client.
    //   Ex : "Thieboudienne  x2  →  5000 FCFA"
    //
    //   Un panier = une liste de LignePanier
    // ╚══════════════════════════════════════════════════════╝
    public class LignePanier
    {
        // ── Propriétés ─────────────────────────────────────

        // Le produit concerné par cette ligne
        public Produit Produit  { get; set; }

        // La quantité commandée
        public int     Quantite { get; set; }

        // Le sous-total = Prix x Quantité (calculé automatiquement)
        // "=>" veut dire que c'est calculé à chaque fois qu'on y accède
        public decimal SousTotal => Produit.CalculerTotal(Quantite);

        // ── Constructeur ───────────────────────────────────
        // Par défaut on met quantité = 1
        public LignePanier(Produit p, int qte = 1)
        {
            Produit  = p;
            Quantite = qte;
        }
    }
}
