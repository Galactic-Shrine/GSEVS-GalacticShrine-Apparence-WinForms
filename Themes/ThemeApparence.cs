#nullable enable
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using GalacticShrine.Enumerations.Apparence;
using GsPFacade = global::GalacticShrine.GsP.GsP;

namespace GalacticShrine.Apparence.Themes {

	/**
	 * <summary>
	 *   [FR] Représente un thème d'apparence chargé en mémoire.
	 *   [EN] Represents an appearance theme loaded in memory.
	 * </summary>
	 **/
	public sealed class ThemeApparence : IDisposable {

		public string NomDuTheme { get; }

		public SourceTheme Source { get; }

		public Image Fonds { get; }

		public Image BordureHaut { get; }
		public Image BordureBas { get; }
		public Image BordureGauche { get; }
		public Image BordureDroite { get; }

		public Image BordureArrondiHautGauche { get; }
		public Image BordureArrondiHautDroite { get; }
		public Image BordureArrondiBasGauche { get; }
		public Image BordureArrondiBasDroite { get; }

		public Image BordureCarreHautGauche { get; }
		public Image BordureCarreHautDroite { get; }
		public Image BordureCarreBasGauche { get; }
		public Image BordureCarreBasDroite { get; }

		public Image[] BorduresBarreTitre { get; }
		public Image[] BorduresArrondiGaucheBarreTitre { get; }
		public Image[] BorduresArrondiDroiteBarreTitre { get; }
		public Image[] BorduresCarreGaucheBarreTitre { get; }
		public Image[] BorduresCarreDroiteBarreTitre { get; }

		public Image Fermeture { get; }
		public Image Reduire { get; }
		public Image ModeEcranPlein { get; }
		public Image ModeEcranNormal { get; }
		public Image GripDeRedimensionnement { get; }
		public Image GripDeRedimensionnementSombre { get; }

		public int HauteurBarreTitre => BorduresBarreTitre.Length > 0 ? BorduresBarreTitre[0].Height : 28;

		public int TailleBordure => Math.Max(1, BordureGauche.Width);

		private ThemeApparence(string NomDuTheme, SourceTheme Source) {
			this.NomDuTheme = NomDuTheme;
			this.Source = Source;

			Color Fond = Source == SourceTheme.Secours && string.Equals(NomDuTheme, "Lumineux", StringComparison.OrdinalIgnoreCase)
				? Color.FromArgb(170, 180, 188)
				: Color.FromArgb(45, 55, 65);

			Color Bordure = Color.FromArgb(145, 160, 172);
			Color Barre = Color.FromArgb(72, 86, 98);

			Fonds = CreerTuile(Fond, 8, 8);
			BordureHaut = CreerTuile(Bordure, 4, 4);
			BordureBas = CreerTuile(Bordure, 4, 4);
			BordureGauche = CreerTuile(Bordure, 4, 4);
			BordureDroite = CreerTuile(Bordure, 4, 4);

			BordureArrondiHautGauche = CreerCoin(Bordure, Fond, true, true);
			BordureArrondiHautDroite = CreerCoin(Bordure, Fond, false, true);
			BordureArrondiBasGauche = CreerCoin(Bordure, Fond, true, false);
			BordureArrondiBasDroite = CreerCoin(Bordure, Fond, false, false);
			BordureCarreHautGauche = CreerTuile(Bordure, 8, 8);
			BordureCarreHautDroite = CreerTuile(Bordure, 8, 8);
			BordureCarreBasGauche = CreerTuile(Bordure, 8, 8);
			BordureCarreBasDroite = CreerTuile(Bordure, 8, 8);

			BorduresBarreTitre = [CreerTuile(Barre, 12, 28), CreerTuile(Barre, 12, 28), CreerTuile(Barre, 12, 28)];
			BorduresArrondiGaucheBarreTitre = [CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28)];
			BorduresArrondiDroiteBarreTitre = [CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28)];
			BorduresCarreGaucheBarreTitre = [CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28)];
			BorduresCarreDroiteBarreTitre = [CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28), CreerTuile(Barre, 8, 28)];

			Fermeture = CreerSpriteBouton(Color.FromArgb(190, 70, 70));
			Reduire = CreerSpriteBouton(Color.FromArgb(120, 145, 165));
			ModeEcranPlein = CreerSpriteBouton(Color.FromArgb(120, 145, 165));
			ModeEcranNormal = CreerSpriteBouton(Color.FromArgb(120, 145, 165));
			GripDeRedimensionnement = CreerTuile(Color.FromArgb(190, 200, 210), 16, 16);
			GripDeRedimensionnementSombre = CreerTuile(Color.FromArgb(70, 80, 88), 16, 16);
		}

		public ThemeApparence(string CheminDossier, string NomDuTheme) {
			this.NomDuTheme = NomDuTheme;
			Source = SourceTheme.Dossier;

			Fonds = ChargerDepuisDossier(CheminDossier, "Fenetre/Fonds.png");
			BordureHaut = ChargerDepuisDossier(CheminDossier, "Fenetre/BordureHaut.png");
			BordureBas = ChargerDepuisDossier(CheminDossier, "Fenetre/BordureBas.png");
			BordureGauche = ChargerDepuisDossier(CheminDossier, "Fenetre/BordureGauche.png");
			BordureDroite = ChargerDepuisDossier(CheminDossier, "Fenetre/BordureDroite.png");

			BordureArrondiHautGauche = ChargerDepuisDossier(CheminDossier, "Fenetre/Arrondi/BordureHautGauche.png");
			BordureArrondiHautDroite = ChargerDepuisDossier(CheminDossier, "Fenetre/Arrondi/BordureHautDroite.png");
			BordureArrondiBasGauche = ChargerDepuisDossier(CheminDossier, "Fenetre/Arrondi/BordureBasGauche.png");
			BordureArrondiBasDroite = ChargerDepuisDossier(CheminDossier, "Fenetre/Arrondi/BordureBasDroite.png");

			BordureCarreHautGauche = ChargerDepuisDossier(CheminDossier, "Fenetre/Carre/BordureHautGauche.png");
			BordureCarreHautDroite = ChargerDepuisDossier(CheminDossier, "Fenetre/Carre/BordureHautDroite.png");
			BordureCarreBasGauche = ChargerDepuisDossier(CheminDossier, "Fenetre/Carre/BordureBasGauche.png");
			BordureCarreBasDroite = ChargerDepuisDossier(CheminDossier, "Fenetre/Carre/BordureBasDroite.png");

			BorduresBarreTitre = ChargerBarresDossier(CheminDossier, "BarreTitre/BordureBarreTitreType{0}.png");
			BorduresArrondiGaucheBarreTitre = ChargerBarresDossier(CheminDossier, "BarreTitre/Arrondi/BordureGaucheBarreTitreType{0}.png");
			BorduresArrondiDroiteBarreTitre = ChargerBarresDossier(CheminDossier, "BarreTitre/Arrondi/BordureDroiteBarreTitreType{0}.png");
			BorduresCarreGaucheBarreTitre = ChargerBarresDossier(CheminDossier, "BarreTitre/Carre/BordureGaucheBarreTitreType{0}.png");
			BorduresCarreDroiteBarreTitre = ChargerBarresDossier(CheminDossier, "BarreTitre/Carre/BordureDroiteBarreTitreType{0}.png");

			Fermeture = ChargerDepuisDossier(CheminDossier, "Controleur/Fermeture.png");
			Reduire = ChargerDepuisDossier(CheminDossier, "Controleur/Reduir.png");
			ModeEcranPlein = ChargerDepuisDossier(CheminDossier, "Controleur/EcranPlein.png");
			ModeEcranNormal = ChargerDepuisDossier(CheminDossier, "Controleur/EcranNormal.png");
			GripDeRedimensionnement = ChargerDepuisDossier(CheminDossier, "Controleur/GripDeRedimensionnement.png");
			GripDeRedimensionnementSombre = ChargerDepuisDossier(CheminDossier, "Controleur/GripDeRedimensionnementSombre.png");
		}

		public static ThemeApparence DepuisGsP(string CheminGsP, string NomDuTheme) {
			using GsPFacade Paquet = new();
			Paquet.Ouvrir(CheminGsP);

			return new ThemeApparence(Paquet, NomDuTheme);
		}

		private ThemeApparence(GsPFacade Paquet, string NomDuTheme) {
			this.NomDuTheme = NomDuTheme;
			Source = SourceTheme.GsP;

			Fonds = ChargerDepuisGsP(Paquet, "Fenetre/Fonds.png");
			BordureHaut = ChargerDepuisGsP(Paquet, "Fenetre/BordureHaut.png");
			BordureBas = ChargerDepuisGsP(Paquet, "Fenetre/BordureBas.png");
			BordureGauche = ChargerDepuisGsP(Paquet, "Fenetre/BordureGauche.png");
			BordureDroite = ChargerDepuisGsP(Paquet, "Fenetre/BordureDroite.png");

			BordureArrondiHautGauche = ChargerDepuisGsP(Paquet, "Fenetre/Arrondi/BordureHautGauche.png");
			BordureArrondiHautDroite = ChargerDepuisGsP(Paquet, "Fenetre/Arrondi/BordureHautDroite.png");
			BordureArrondiBasGauche = ChargerDepuisGsP(Paquet, "Fenetre/Arrondi/BordureBasGauche.png");
			BordureArrondiBasDroite = ChargerDepuisGsP(Paquet, "Fenetre/Arrondi/BordureBasDroite.png");

			BordureCarreHautGauche = ChargerDepuisGsP(Paquet, "Fenetre/Carre/BordureHautGauche.png");
			BordureCarreHautDroite = ChargerDepuisGsP(Paquet, "Fenetre/Carre/BordureHautDroite.png");
			BordureCarreBasGauche = ChargerDepuisGsP(Paquet, "Fenetre/Carre/BordureBasGauche.png");
			BordureCarreBasDroite = ChargerDepuisGsP(Paquet, "Fenetre/Carre/BordureBasDroite.png");

			BorduresBarreTitre = ChargerBarresGsP(Paquet, "BarreTitre/BordureBarreTitreType{0}.png");
			BorduresArrondiGaucheBarreTitre = ChargerBarresGsP(Paquet, "BarreTitre/Arrondi/BordureGaucheBarreTitreType{0}.png");
			BorduresArrondiDroiteBarreTitre = ChargerBarresGsP(Paquet, "BarreTitre/Arrondi/BordureDroiteBarreTitreType{0}.png");
			BorduresCarreGaucheBarreTitre = ChargerBarresGsP(Paquet, "BarreTitre/Carre/BordureGaucheBarreTitreType{0}.png");
			BorduresCarreDroiteBarreTitre = ChargerBarresGsP(Paquet, "BarreTitre/Carre/BordureDroiteBarreTitreType{0}.png");

			Fermeture = ChargerDepuisGsP(Paquet, "Controleur/Fermeture.png");
			Reduire = ChargerDepuisGsP(Paquet, "Controleur/Reduir.png");
			ModeEcranPlein = ChargerDepuisGsP(Paquet, "Controleur/EcranPlein.png");
			ModeEcranNormal = ChargerDepuisGsP(Paquet, "Controleur/EcranNormal.png");
			GripDeRedimensionnement = ChargerDepuisGsP(Paquet, "Controleur/GripDeRedimensionnement.png");
			GripDeRedimensionnementSombre = ChargerDepuisGsP(Paquet, "Controleur/GripDeRedimensionnementSombre.png");
		}

		public static ThemeApparence Secours(string NomDuTheme = "Sombre") {
			return new ThemeApparence(NomDuTheme, SourceTheme.Secours);
		}

		private static Image[] ChargerBarresDossier(string CheminDossier, string Format) {
			return [
				ChargerDepuisDossier(CheminDossier, string.Format(Format, 1)),
				ChargerDepuisDossier(CheminDossier, string.Format(Format, 2)),
				ChargerDepuisDossier(CheminDossier, string.Format(Format, 3))
			];
		}

		private static Image[] ChargerBarresGsP(GsPFacade Paquet, string Format) {
			return [
				ChargerDepuisGsP(Paquet, string.Format(Format, 1)),
				ChargerDepuisGsP(Paquet, string.Format(Format, 2)),
				ChargerDepuisGsP(Paquet, string.Format(Format, 3))
			];
		}

		private static Image ChargerDepuisDossier(string CheminDossier, string CheminRelatif) {
			string Chemin = Path.Combine(CheminDossier, CheminRelatif.Replace('/', Path.DirectorySeparatorChar));

			using Image ImageChargee = Image.FromFile(Chemin);
			return new Bitmap(ImageChargee);
		}

		private static Image ChargerDepuisGsP(GsPFacade Paquet, string CheminInterne) {
			byte[] Donnees = Paquet.Lire(CheminInterne);

			using MemoryStream Flux = new(Donnees);
			using Image ImageChargee = Image.FromStream(Flux);
			return new Bitmap(ImageChargee);
		}

		private static Bitmap CreerTuile(Color Couleur, int Largeur, int Hauteur) {
			Bitmap Bitmap = new(Largeur, Hauteur);

			using Graphics Graphique = Graphics.FromImage(Bitmap);
			using SolidBrush Brosse = new(Couleur);
			Graphique.FillRectangle(Brosse, 0, 0, Largeur, Hauteur);

			return Bitmap;
		}

		private static Bitmap CreerCoin(Color Bordure, Color Fond, bool Gauche, bool Haut) {
			Bitmap Bitmap = new(8, 8);

			using Graphics Graphique = Graphics.FromImage(Bitmap);
			Graphique.Clear(Color.Transparent);

			using SolidBrush BrosseBordure = new(Bordure);
			Graphique.FillRectangle(BrosseBordure, 0, 0, 8, 8);

			return Bitmap;
		}

		private static Bitmap CreerSpriteBouton(Color Couleur) {
			Bitmap Bitmap = new(54, 18);

			using Graphics Graphique = Graphics.FromImage(Bitmap);

			using SolidBrush Normal = new(Couleur);
			using SolidBrush Survol = new(ControlPaint.Light(Couleur));
			using SolidBrush Desactive = new(Color.FromArgb(95, Couleur));

			Graphique.FillRectangle(Normal, 0, 0, 18, 18);
			Graphique.FillRectangle(Survol, 18, 0, 18, 18);
			Graphique.FillRectangle(Desactive, 36, 0, 18, 18);

			return Bitmap;
		}

		public void Dispose() {
			Fonds.Dispose();
			BordureHaut.Dispose();
			BordureBas.Dispose();
			BordureGauche.Dispose();
			BordureDroite.Dispose();
			BordureArrondiHautGauche.Dispose();
			BordureArrondiHautDroite.Dispose();
			BordureArrondiBasGauche.Dispose();
			BordureArrondiBasDroite.Dispose();
			BordureCarreHautGauche.Dispose();
			BordureCarreHautDroite.Dispose();
			BordureCarreBasGauche.Dispose();
			BordureCarreBasDroite.Dispose();

			Disposer(BorduresBarreTitre);
			Disposer(BorduresArrondiGaucheBarreTitre);
			Disposer(BorduresArrondiDroiteBarreTitre);
			Disposer(BorduresCarreGaucheBarreTitre);
			Disposer(BorduresCarreDroiteBarreTitre);

			Fermeture.Dispose();
			Reduire.Dispose();
			ModeEcranPlein.Dispose();
			ModeEcranNormal.Dispose();
			GripDeRedimensionnement.Dispose();
			GripDeRedimensionnementSombre.Dispose();
		}

		private static void Disposer(Image[] Images) {
			foreach(Image Image in Images) {
				Image.Dispose();
			}
		}
	}
}
