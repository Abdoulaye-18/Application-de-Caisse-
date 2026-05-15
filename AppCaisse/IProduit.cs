namespace AppCaisse
{
    // ╔══════════════════════════════════════════════════════╗
    //   INTERFACE IProduit
    //
    //   Une interface = un contrat.
    //   Toute classe qui "implémente" cette interface
    //   EST OBLIGÉE d'avoir ces propriétés et ces méthodes.
    // ╚══════════════════════════════════════════════════════╝
    public interface IProduit
    {
        // ── Propriétés obligatoires ────────────────────────
        string  Nom       { get; set; }  // nom du produit
        decimal Prix      { get; set; }  // prix unitaire
        string  Categorie { get; set; }  // catégorie du produit

        // ── Méthodes obligatoires ──────────────────────────

        // Retourne une description lisible du produit
        string Afficher();

        // Retourne le prix total selon la quantité achetée
        decimal CalculerTotal(int quantite);
    }
}
