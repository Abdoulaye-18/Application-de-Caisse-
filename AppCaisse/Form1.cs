using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace AppCaisse
{
    // ╔══════════════════════════════════════════════════════╗
    //   FORMULAIRE PRINCIPAL — Form1
    //   Partie PRODUITS = cartes avec images (comme un POS)
    //   Partie PANIER   = tableau ListView
    // ╚══════════════════════════════════════════════════════╝
    public partial class Form1 : Form
    {
        // Tableau du panier (dans groupBox2)
        private ListView listePanier;

        // Panel scrollable qui contient les cartes produits
        private FlowLayoutPanel panelCartes;

        // Panel des boutons de catégories (en haut de groupBox1)
        private FlowLayoutPanel panelCategories;

        // Catégorie active ("" = toutes)
        private string categorieActive = "";

        // ── Couleurs du thème ──────────────────────────────
        private readonly Color FOND_CARTE   = Color.White;
        private readonly Color FOND_SURVOL  = Color.FromArgb(210, 228, 245);
        private readonly Color VERT_PRIX    = Color.FromArgb(0, 130, 80);
        private readonly Color TEXTE_BLANC  = Color.FromArgb(30, 30, 30);
        private readonly Color FOND_CAT_ON  = Color.SteelBlue;
        private readonly Color FOND_CAT_OFF = Color.FromArgb(180, 210, 230);

        // ══════════════════════════════════════════════════
        //  CONSTRUCTEUR
        // ══════════════════════════════════════════════════
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;


            CreerPanelCategories();  // boutons Tous / Plats / Boissons...
            CreerPanelCartes();      // grille des cartes produits
            CreerListePanier();      // tableau du panier

            AfficherCartes("");      // on affiche tous les produits
        }

        // ══════════════════════════════════════════════════
        //  BOUTONS CATÉGORIES (en haut de groupBox1)
        // ══════════════════════════════════════════════════
        private void CreerPanelCategories()
        {
            panelCategories = new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                Height        = 50,
                BackColor     = SystemColors.GradientInactiveCaption,
                FlowDirection = FlowDirection.LeftToRight,
                Padding       = new Padding(5, 6, 5, 6),
                WrapContents  = false
            };

            // On collecte les catégories uniques
            var categories = GestionStock.Catalogue
                .Select(p => p.Categorie)
                .Distinct()
                .ToList();

            // Bouton "Tous" en premier
            AjouterBoutonCategorie("🏪 Tous", "");

            // Un bouton par catégorie
            foreach (var cat in categories)
                AjouterBoutonCategorie(cat, cat);

            groupBox1.Controls.Add(panelCategories);
        }

        // Crée un bouton de catégorie et l'ajoute au panel
        private void AjouterBoutonCategorie(string texte, string valeur)
        {
            var btn = new Button
            {
                Text      = texte,
                Tag       = valeur,
                Height    = 34,
                AutoSize  = true,
                Padding   = new Padding(12, 0, 12, 0),
                Margin    = new Padding(3, 0, 3, 0),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = valeur == categorieActive ? FOND_CAT_ON : FOND_CAT_OFF,
                ForeColor = Color.FromArgb(30, 30, 30),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize  = 0;
            // On utilise la même couleur que le fond pour "simuler" un bord invisible
            // (Transparent n'est pas accepté par ButtonBase)

            // Au clic : on change la catégorie active et on recharge
            btn.Click += (s, e) =>
            {
                categorieActive = valeur;
                // Recolorer tous les boutons
                foreach (Control c in panelCategories.Controls)
                    if (c is Button b)
                        b.BackColor = (string)b.Tag == categorieActive ? FOND_CAT_ON : FOND_CAT_OFF;

                AfficherCartes(categorieActive);
            };

            panelCategories.Controls.Add(btn);
        }

        // ══════════════════════════════════════════════════
        //  PANEL DES CARTES PRODUITS
        // ══════════════════════════════════════════════════
        private void CreerPanelCartes()
        {
            // Panel scrollable qui va contenir toutes les cartes
            panelCartes = new FlowLayoutPanel
            {
                Dock          = DockStyle.Fill,
                AutoScroll    = true,
                BackColor     = SystemColors.GradientInactiveCaption,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = true,
                Padding       = new Padding(8)
            };

            groupBox1.Controls.Add(panelCartes);
        }

        // Affiche les cartes filtrées par catégorie
        private void AfficherCartes(string categorie)
        {
            panelCartes.Controls.Clear();  // on vide d'abord

            // On filtre : si catégorie vide → on affiche tout
            var produits = string.IsNullOrEmpty(categorie)
                ? GestionStock.Catalogue
                : GestionStock.Catalogue.Where(p => p.Categorie == categorie).ToList();

            foreach (Produit p in produits)
                panelCartes.Controls.Add(CreerCarte(p));
        }

        // ══════════════════════════════════════════════════
        //  CRÉATION D'UNE CARTE PRODUIT
        // ══════════════════════════════════════════════════
        private Panel CreerCarte(Produit produit)
        {
            // Conteneur de la carte
            var carte = new Panel
            {
                Width     = 170,
                Height    = 200,
                Margin    = new Padding(8),
                BackColor = FOND_CARTE,
                Cursor    = Cursors.Hand,
                Tag       = produit   // on stocke le produit sur la carte
            };

            // ── Zone image du produit ──────────────────────
            // On utilise un Control générique selon si l'image existe ou non
            Control zoneImage;

            string cheminImage = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                produit.ImagePath);

            if (File.Exists(cheminImage))
            {
                // Image trouvée → on utilise un PictureBox
                var picBox = new PictureBox
                {
                    Width     = 170,
                    Height    = 120,
                    Location  = new Point(0, 0),
                    SizeMode  = PictureBoxSizeMode.Zoom,  // image proportionnelle
                    BackColor = FOND_CARTE,
                    Image     = Image.FromFile(cheminImage)
                };
                zoneImage = picBox;
            }
            else
            {
                // Image absente → on affiche l'emoji dans un Label
                // (Label accepte TextAlign, PictureBox non)
                var lblEmoji = new Label
                {
                    Width     = 170,
                    Height    = 120,
                    Location  = new Point(0, 0),
                    Font      = new Font("Segoe UI Emoji", 36f),
                    Text      = produit.Emoji,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = TEXTE_BLANC,
                    BackColor = FOND_CARTE
                };
                zoneImage = lblEmoji;
            }

            // ── Nom du produit ─────────────────────────────
            var lblNom = new Label
            {
                Text      = produit.Nom,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TEXTE_BLANC,
                BackColor = Color.Transparent,
                Width     = 170,
                Height    = 30,
                Location  = new Point(0, 122),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // ── Prix du produit ────────────────────────────
            var lblPrix = new Label
            {
                Text      = $"{produit.Prix:N0} FCFA",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = VERT_PRIX,
                BackColor = Color.FromArgb(20, 32, 178, 140),
                Width     = 170,
                Height    = 30,
                Location  = new Point(0, 155),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // On assemble la carte
            carte.Controls.Add(zoneImage);
            carte.Controls.Add(lblNom);
            carte.Controls.Add(lblPrix);

            // ── Effet survol (hover) ───────────────────────
            var tousControles = new Control[] { carte, zoneImage, lblNom, lblPrix };
            foreach (var ctrl in tousControles)
            {
                ctrl.MouseEnter += (s, e) => carte.BackColor = FOND_SURVOL;
                ctrl.MouseLeave += (s, e) => carte.BackColor = FOND_CARTE;

                // Au clic → ajouter au panier
                ctrl.Click += (s, e) =>
                {
                    GestionStock.AjouterAuPanier(produit);
                    MettreAJourPanier();
                    // Flash vert pour confirmer l'ajout
                    carte.BackColor = Color.FromArgb(30, 80, 60);
                    var timer = new System.Windows.Forms.Timer { Interval = 200 };
                    timer.Tick += (ts, te) => { carte.BackColor = FOND_CARTE; timer.Stop(); };
                    timer.Start();
                };
            }

            return carte;
        }

        // ══════════════════════════════════════════════════
        //  TABLEAU DU PANIER (dans groupBox2)
        // ══════════════════════════════════════════════════
        private void CreerListePanier()
        {
            listePanier = new ListView
            {
                View          = View.Details,
                FullRowSelect = true,
                GridLines     = true,
                Font          = new Font("Segoe UI", 11F),
                Dock          = DockStyle.Fill,
                BackColor     = Color.White,
                BorderStyle   = BorderStyle.None
            };

            listePanier.Columns.Add("Produit", 170);
            listePanier.Columns.Add("Qté",      50);
            listePanier.Columns.Add("Total",   120);

            groupBox2.Controls.Add(listePanier);
        }

        // Met à jour le tableau panier + le champ TOTAL ACHAT
        private void MettreAJourPanier()
        {
            listePanier.Items.Clear();

            foreach (LignePanier ligne in GestionStock.Panier)
            {
                var item = new ListViewItem(ligne.Produit.Nom);
                item.SubItems.Add(ligne.Quantite.ToString());
                item.SubItems.Add($"{ligne.SousTotal:N0} FCFA");
                item.Tag = ligne;
                listePanier.Items.Add(item);
            }

            // Mise à jour du total
            textBox3.Text      = $"{GestionStock.Total():N0} FCFA";
            textBox3.BackColor = Color.White;
            textBox3.ForeColor = Color.FromArgb(0, 130, 80);
            textBox3.Font      = new Font("Segoe UI", 12f, FontStyle.Bold);
        }

        // ══════════════════════════════════════════════════
        //  BOUTONS
        // ══════════════════════════════════════════════════

        // BOUTON ➕ Ajouter — ajoute un nouveau produit au catalogue
        private void button1_Click(object sender, EventArgs e)
        {
            string nom     = textBox1.Text.Trim();
            string prixTxt = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(prixTxt))
            {
                MessageBox.Show("Remplissez le Nom et le Prix !",
                    "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(prixTxt, out decimal prix) || prix <= 0)
            {
                MessageBox.Show("Le prix doit être un nombre positif !",
                    "Prix invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Produit ajouté sans image (emoji par défaut)
            var nouveau = new Produit(0, nom, prix, "Divers", "🛍", "");
            GestionStock.AjouterProduit(nouveau);

            textBox1.Clear();
            textBox2.Clear();

            // On recharge les cartes
            AfficherCartes(categorieActive);
            // On recrée les catégories au cas où "Divers" est nouvelle
            CreerPanelCategories();

            MessageBox.Show($"✅ \"{nom}\" ajouté avec succès !",
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // BOUTON 🛒 Ajout Panier — ajoute le produit sélectionné dans le panier
        // (utile si l'utilisateur préfère cliquer ce bouton plutôt que la carte)
        private void button2_Click(object sender, EventArgs e)
        {
            // On cherche un produit sélectionné dans le panier (pour augmenter la qté)
            if (listePanier.SelectedItems.Count > 0)
            {
                var ligne = (LignePanier)listePanier.SelectedItems[0].Tag;
                GestionStock.AjouterAuPanier(ligne.Produit);
                MettreAJourPanier();
                return;
            }

            MessageBox.Show("Cliquez directement sur une carte produit pour l'ajouter au panier !",
                "Astuce", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // BOUTON ❌ Supprimer
        private void button3_Click(object sender, EventArgs e)
        {
            // CAS 1 : supprimer une ligne du panier
            if (listePanier.SelectedItems.Count > 0)
            {
                var ligne = (LignePanier)listePanier.SelectedItems[0].Tag;
                GestionStock.SupprimerDuPanier(ligne.Produit.Id);
                MettreAJourPanier();
                return;
            }

            MessageBox.Show("Sélectionnez une ligne dans le panier pour la supprimer !",
                "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // BOUTON 🧾 Facture
        private void button4_Click(object sender, EventArgs e)
        {
            if (GestionStock.Panier.Count == 0)
            {
                MessageBox.Show("Le panier est vide !",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int numFact = GestionStock.ProchainNumFacture();
            var sb = new StringBuilder();

            sb.AppendLine("══════════════════════════════");
            sb.AppendLine("        🏪  CAISSEPRO         ");
            sb.AppendLine("══════════════════════════════");
            sb.AppendLine($"  N° Facture : #{numFact}");
            sb.AppendLine($"  Date : {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine("──────────────────────────────");
            sb.AppendLine($"  {"PRODUIT",-18} {"QTÉ",3} {"TOTAL",10}");
            sb.AppendLine("──────────────────────────────");

            foreach (LignePanier ligne in GestionStock.Panier)
                sb.AppendLine($"  {ligne.Produit.Nom,-18} {ligne.Quantite,3} {ligne.SousTotal,8:N0} F");

            sb.AppendLine("──────────────────────────────");
            sb.AppendLine($"  {"TOTAL",-18} {"",3} {GestionStock.Total(),8:N0} F");
            sb.AppendLine("══════════════════════════════");
            sb.AppendLine("   Merci pour votre achat ! 🙏");

            MessageBox.Show(sb.ToString(), $"🧾 Facture #{numFact}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            GestionStock.ViderPanier();
            MettreAJourPanier();
        }

        // ══════════════════════════════════════════════════
        //  Événements vides (gardés pour le Designer)
        // ══════════════════════════════════════════════════
        private void Form1_Load(object sender, EventArgs e)     { }
        private void label1_Click(object sender, EventArgs e)   { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e)   { }
        private void label3_Click(object sender, EventArgs e)   { }
        private void label4_Click(object sender, EventArgs e)   { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}
