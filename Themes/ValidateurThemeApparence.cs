#nullable enable
using System;
using System.Drawing;

namespace GalacticShrine.Apparence.Themes {

	/**
	 * <summary>
	 *   [FR] Valide et analyse les ressources chargées d'un thème d'apparence.
	 *   [EN] Validates and analyzes the loaded resources of an appearance theme.
	 * </summary>
	 **/
	public static class ValidateurThemeApparence {

		private const int NombreEtatsBouton = 3;

		public static RapportThemeApparence Analyser(ThemeApparence Theme) {
			ArgumentNullException.ThrowIfNull(Theme);

			RapportThemeApparence Rapport = new(Theme.NomDuTheme, Theme.Source);

			VerifierImage(Rapport, nameof(Theme.Fonds), Theme.Fonds);
			VerifierImage(Rapport, nameof(Theme.BordureHaut), Theme.BordureHaut);
			VerifierImage(Rapport, nameof(Theme.BordureBas), Theme.BordureBas);
			VerifierImage(Rapport, nameof(Theme.BordureGauche), Theme.BordureGauche);
			VerifierImage(Rapport, nameof(Theme.BordureDroite), Theme.BordureDroite);

			VerifierImage(Rapport, nameof(Theme.BordureArrondiHautGauche), Theme.BordureArrondiHautGauche);
			VerifierImage(Rapport, nameof(Theme.BordureArrondiHautDroite), Theme.BordureArrondiHautDroite);
			VerifierImage(Rapport, nameof(Theme.BordureArrondiBasGauche), Theme.BordureArrondiBasGauche);
			VerifierImage(Rapport, nameof(Theme.BordureArrondiBasDroite), Theme.BordureArrondiBasDroite);

			VerifierImage(Rapport, nameof(Theme.BordureCarreHautGauche), Theme.BordureCarreHautGauche);
			VerifierImage(Rapport, nameof(Theme.BordureCarreHautDroite), Theme.BordureCarreHautDroite);
			VerifierImage(Rapport, nameof(Theme.BordureCarreBasGauche), Theme.BordureCarreBasGauche);
			VerifierImage(Rapport, nameof(Theme.BordureCarreBasDroite), Theme.BordureCarreBasDroite);

			VerifierTableauImages(Rapport, nameof(Theme.BorduresBarreTitre), Theme.BorduresBarreTitre, 3);
			VerifierTableauImages(Rapport, nameof(Theme.BorduresArrondiGaucheBarreTitre), Theme.BorduresArrondiGaucheBarreTitre, 3);
			VerifierTableauImages(Rapport, nameof(Theme.BorduresArrondiDroiteBarreTitre), Theme.BorduresArrondiDroiteBarreTitre, 3);
			VerifierTableauImages(Rapport, nameof(Theme.BorduresCarreGaucheBarreTitre), Theme.BorduresCarreGaucheBarreTitre, 3);
			VerifierTableauImages(Rapport, nameof(Theme.BorduresCarreDroiteBarreTitre), Theme.BorduresCarreDroiteBarreTitre, 3);

			AnalyserSpriteBouton(Rapport, nameof(Theme.Fermeture), Theme.Fermeture);
			AnalyserSpriteBouton(Rapport, nameof(Theme.Reduire), Theme.Reduire);
			AnalyserSpriteBouton(Rapport, nameof(Theme.ModeEcranPlein), Theme.ModeEcranPlein);
			AnalyserSpriteBouton(Rapport, nameof(Theme.ModeEcranNormal), Theme.ModeEcranNormal);

			VerifierImage(Rapport, nameof(Theme.GripDeRedimensionnement), Theme.GripDeRedimensionnement);
			VerifierImage(Rapport, nameof(Theme.GripDeRedimensionnementSombre), Theme.GripDeRedimensionnementSombre);

			Rapport.AjouterMetrique("HauteurBarreTitre", $"{Theme.HauteurBarreTitre}px");
			Rapport.AjouterMetrique("TailleBordure", $"{Theme.TailleBordure}px");
			Rapport.AjouterMetrique("CoinHautGauche", FormaterTaille(Theme.BordureArrondiHautGauche));
			Rapport.AjouterMetrique("CoinHautDroite", FormaterTaille(Theme.BordureArrondiHautDroite));
			Rapport.AjouterMetrique("CoinBasGauche", FormaterTaille(Theme.BordureArrondiBasGauche));
			Rapport.AjouterMetrique("CoinBasDroite", FormaterTaille(Theme.BordureArrondiBasDroite));

			return Rapport;
		}

		private static void VerifierImage(RapportThemeApparence Rapport, string Nom, Image? Image) {
			if(Image is null) {
				Rapport.AjouterErreur($"{Nom} est manquante.");
				return;
			}

			if(Image.Width <= 0 || Image.Height <= 0) {
				Rapport.AjouterErreur($"{Nom} a une taille invalide.");
				return;
			}

			Rapport.AjouterMetrique(Nom, FormaterTaille(Image));
		}

		private static void VerifierTableauImages(RapportThemeApparence Rapport, string Nom, Image[]? Images, int NombreAttendu) {
			if(Images is null) {
				Rapport.AjouterErreur($"{Nom} est manquant.");
				return;
			}

			if(Images.Length < NombreAttendu) {
				Rapport.AjouterErreur($"{Nom} contient {Images.Length} image(s), {NombreAttendu} attendue(s).");
			}

			for(int Index = 0; Index < Images.Length; Index++) {
				VerifierImage(Rapport, $"{Nom}[{Index + 1}]", Images[Index]);
			}
		}

		private static void AnalyserSpriteBouton(RapportThemeApparence Rapport, string Nom, Image? Sprite) {
			VerifierImage(Rapport, Nom, Sprite);

			if(Sprite is null) {
				return;
			}

			bool Vertical = EstSpriteVertical(Sprite);
			bool Horizontal = Sprite.Width % NombreEtatsBouton == 0;

			if(!Vertical && !Horizontal) {
				Rapport.AjouterAvertissement($"{Nom} ne semble pas contenir {NombreEtatsBouton} états réguliers.");
				return;
			}

			Size TailleEtat = ObtenirTailleEtatSprite(Sprite);
			string Orientation = Vertical ? "Vertical" : "Horizontal";

			Rapport.AjouterMetrique($"{Nom}.Orientation", Orientation);
			Rapport.AjouterMetrique($"{Nom}.TailleEtat", $"{TailleEtat.Width}x{TailleEtat.Height}");
		}

		private static bool EstSpriteVertical(Image Sprite) {
			return Sprite.Height % NombreEtatsBouton == 0 &&
				(Sprite.Width % NombreEtatsBouton != 0 || Sprite.Height > Sprite.Width);
		}

		private static Size ObtenirTailleEtatSprite(Image Sprite) {
			if(EstSpriteVertical(Sprite)) {
				return new Size(Sprite.Width, Math.Max(1, Sprite.Height / NombreEtatsBouton));
			}

			return new Size(Math.Max(1, Sprite.Width / NombreEtatsBouton), Sprite.Height);
		}

		private static string FormaterTaille(Image Image) {
			return $"{Image.Width}x{Image.Height}";
		}
	}
}
