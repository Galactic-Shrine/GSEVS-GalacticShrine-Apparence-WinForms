#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

using GalacticShrine.Configuration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Interface.Rendu;
using GalacticShrine.Apparence.Themes;
using GalacticShrine.Apparence.WinForms.Convertisseurs;
using GalacticShrine.Enumeration;

namespace GalacticShrine.Apparence.Rendu.WinForms {

	/**
	 * <summary>
	 *   [FR] Moteur de rendu WinForms de GalacticShrine.Apparence.
	 *   [EN] WinForms rendering engine of GalacticShrine.Apparence.
	 * </summary>
	 **/
	public sealed class RenduWinForms : RenduApparenceInterface<ContexteRenduWinForms> {

		public void Dessiner(ContexteRenduWinForms Contexte) {
			DessinPixel.Configurer(Contexte.Graphique);

			DessinerFond(Contexte);
			DessinerBordures(Contexte);
			DessinerTitreEtIcone(Contexte);
			DessinerGrip(Contexte);
			DessinerBoutons(Contexte);
		}

		private static void DessinerFond(ContexteRenduWinForms Contexte) {
			DessinPixel.DessinerTuile(Contexte.Graphique, Contexte.Theme.Fonds, Contexte.ZoneClient);
		}

		private static void DessinerBordures(ContexteRenduWinForms Contexte) {
			ThemeApparence Theme = Contexte.Theme;
			OptionsApparence Options = Contexte.Options;
			Rectangle Zone = Contexte.ZoneClient;

			int Type = Math.Clamp(Options.TypeBarreTitre, 1, 3) - 1;
			bool CoinsArrondis = Options.CoinsArrondis && !Contexte.EstAgrandie;

			Image CoinHautGauche = ObtenirCoinHautGauche(Theme, Options, Type, CoinsArrondis);
			Image CoinHautDroite = ObtenirCoinHautDroite(Theme, Options, Type, CoinsArrondis);
			Image CoinBasGauche = CoinsArrondis ? Theme.BordureArrondiBasGauche : Theme.BordureCarreBasGauche;
			Image CoinBasDroite = CoinsArrondis ? Theme.BordureArrondiBasDroite : Theme.BordureCarreBasDroite;

			DessinerBlocHaut(Contexte, CoinHautGauche, CoinHautDroite, Type);
			DessinerBlocGauche(Contexte, CoinHautGauche, CoinBasGauche);
			DessinerBlocDroit(Contexte, CoinHautDroite, CoinBasDroite);
			DessinerBlocBas(Contexte, CoinBasGauche, CoinBasDroite);
		}

		private static Image ObtenirCoinHautGauche(ThemeApparence Theme, OptionsApparence Options, int Type, bool CoinsArrondis) {
			if(Options.AfficherBarreTitre) {
				return CoinsArrondis
					? Theme.BorduresArrondiGaucheBarreTitre[Type]
					: Theme.BorduresCarreGaucheBarreTitre[Type];
			}

			return CoinsArrondis
				? Theme.BordureArrondiHautGauche
				: Theme.BordureCarreHautGauche;
		}

		private static Image ObtenirCoinHautDroite(ThemeApparence Theme, OptionsApparence Options, int Type, bool CoinsArrondis) {
			if(Options.AfficherBarreTitre) {
				return CoinsArrondis
					? Theme.BorduresArrondiDroiteBarreTitre[Type]
					: Theme.BorduresCarreDroiteBarreTitre[Type];
			}

			return CoinsArrondis
				? Theme.BordureArrondiHautDroite
				: Theme.BordureCarreHautDroite;
		}

		private static void DessinerBlocHaut(ContexteRenduWinForms Contexte, Image CoinHautGauche, Image CoinHautDroite, int Type) {
			ThemeApparence Theme = Contexte.Theme;
			OptionsApparence Options = Contexte.Options;
			Graphics Graphique = Contexte.Graphique;
			Rectangle Zone = Contexte.ZoneClient;

			if(Options.AfficherBarreTitre) {
				Image BarreCentre = Theme.BorduresBarreTitre[Type];

				DessinPixel.DessinerImage(Graphique, CoinHautGauche, new Rectangle(0, 0, CoinHautGauche.Width, CoinHautGauche.Height));
				DessinPixel.DessinerTuile(
					Graphique,
					BarreCentre,
					new Rectangle(
						CoinHautGauche.Width,
						0,
						Zone.Width - CoinHautGauche.Width - CoinHautDroite.Width,
						BarreCentre.Height
					)
				);
				DessinPixel.DessinerImage(Graphique, CoinHautDroite, new Rectangle(Zone.Width - CoinHautDroite.Width, 0, CoinHautDroite.Width, CoinHautDroite.Height));
				return;
			}

			DessinPixel.DessinerImage(Graphique, CoinHautGauche, new Rectangle(0, 0, CoinHautGauche.Width, CoinHautGauche.Height));
			DessinPixel.DessinerTuile(
				Graphique,
				Theme.BordureHaut,
				new Rectangle(
					CoinHautGauche.Width,
					0,
					Zone.Width - CoinHautGauche.Width - CoinHautDroite.Width,
					Theme.BordureHaut.Height
				)
			);
			DessinPixel.DessinerImage(Graphique, CoinHautDroite, new Rectangle(Zone.Width - CoinHautDroite.Width, 0, CoinHautDroite.Width, CoinHautDroite.Height));
		}

		private static void DessinerBlocGauche(ContexteRenduWinForms Contexte, Image CoinHautGauche, Image CoinBasGauche) {
			ThemeApparence Theme = Contexte.Theme;
			Graphics Graphique = Contexte.Graphique;
			Rectangle Zone = Contexte.ZoneClient;

			int Y = CoinHautGauche.Height;
			int Hauteur = Zone.Height - CoinHautGauche.Height - CoinBasGauche.Height;

			if(Hauteur <= 0) {
				return;
			}

			DessinPixel.DessinerTuile(Graphique, Theme.BordureGauche, new Rectangle(0, Y, Theme.BordureGauche.Width, Hauteur));
		}

		private static void DessinerBlocDroit(ContexteRenduWinForms Contexte, Image CoinHautDroite, Image CoinBasDroite) {
			ThemeApparence Theme = Contexte.Theme;
			Graphics Graphique = Contexte.Graphique;
			Rectangle Zone = Contexte.ZoneClient;

			int X = Zone.Width - Theme.BordureDroite.Width;
			int Y = CoinHautDroite.Height;
			int Hauteur = Zone.Height - CoinHautDroite.Height - CoinBasDroite.Height;

			if(Hauteur <= 0) {
				return;
			}

			DessinPixel.DessinerTuile(Graphique, Theme.BordureDroite, new Rectangle(X, Y, Theme.BordureDroite.Width, Hauteur));
		}

		private static void DessinerBlocBas(ContexteRenduWinForms Contexte, Image CoinBasGauche, Image CoinBasDroite) {
			ThemeApparence Theme = Contexte.Theme;
			Graphics Graphique = Contexte.Graphique;
			Rectangle Zone = Contexte.ZoneClient;

			int Y = Zone.Height - Theme.BordureBas.Height;

			DessinPixel.DessinerImage(Graphique, CoinBasGauche, new Rectangle(0, Zone.Height - CoinBasGauche.Height, CoinBasGauche.Width, CoinBasGauche.Height));
			DessinPixel.DessinerTuile(
				Graphique,
				Theme.BordureBas,
				new Rectangle(
					CoinBasGauche.Width,
					Y,
					Zone.Width - CoinBasGauche.Width - CoinBasDroite.Width,
					Theme.BordureBas.Height
				)
			);
			DessinPixel.DessinerImage(Graphique, CoinBasDroite, new Rectangle(Zone.Width - CoinBasDroite.Width, Zone.Height - CoinBasDroite.Height, CoinBasDroite.Width, CoinBasDroite.Height));
		}

		private static void DessinerTitreEtIcone(ContexteRenduWinForms Contexte) {
			OptionsApparence Options = Contexte.Options;

			if(!Options.AfficherBarreTitre) {
				return;
			}

			Rectangle Barre = new(0, 0, Contexte.ZoneClient.Width, Contexte.Theme.HauteurBarreTitre);

			if(Options.AfficherIconeBarreTitre) {
				DessinerIcone(Contexte, Barre);
			}

			if(Options.AfficherTitreBarreTitre && !string.IsNullOrWhiteSpace(Contexte.Titre)) {
				DessinerTitre(Contexte, Barre);
			}
		}

		private static void DessinerIcone(ContexteRenduWinForms Contexte, Rectangle Barre) {
			Image? Image = Contexte.ImageIconeTitre;
			Bitmap? IconeTemporaire = null;

			if(Image is null && Contexte.IconeFormulaire is not null) {
				IconeTemporaire = Contexte.IconeFormulaire.ToBitmap();
				Image = IconeTemporaire;
			}

			if(Image is null) {
				return;
			}

			Rectangle? RectangleIcone = CalculerRectangleIconeTitre(Contexte, Barre);

			if(RectangleIcone is null) {
				IconeTemporaire?.Dispose();
				return;
			}

			Contexte.Graphique.DrawImage(Image, RectangleIcone.Value);
			IconeTemporaire?.Dispose();
		}

		private static Rectangle? CalculerRectangleIconeTitre(ContexteRenduWinForms Contexte, Rectangle Barre) {
			OptionsApparence Options = Contexte.Options;

			if(!Options.AfficherIconeBarreTitre || (Contexte.ImageIconeTitre is null && Contexte.IconeFormulaire is null)) {
				return null;
			}

			int Taille = Math.Max(1, Options.TailleIconeTitre);
			int Y = Barre.Top + ((Barre.Height - Taille) / 2) + Options.DecalageVerticalTitre;
			int X;

			if(Options.PositionIconeBarreTitre == Cote.Gauche) {
				X = Options.MargeGaucheIconeTitre;

				foreach(System.Collections.Generic.KeyValuePair<BoutonFenetre, Rectangle> Entree in Contexte.Boutons) {
					Rectangle RectangleBouton = Entree.Value;

					if(RectangleBouton.Right <= Barre.Left + (Barre.Width / 2)) {
						X = Math.Max(X, RectangleBouton.Right + Options.EspacementBoutons + 4);
					}
				}
			}
			else {
				X = Barre.Right - Options.MargeDroiteIconeTitre - Taille;

				foreach(System.Collections.Generic.KeyValuePair<BoutonFenetre, Rectangle> Entree in Contexte.Boutons) {
					Rectangle RectangleBouton = Entree.Value;

					if(RectangleBouton.Left >= Barre.Left + (Barre.Width / 2)) {
						X = Math.Min(X, RectangleBouton.Left - Options.EspacementBoutons - 4 - Taille);
					}
				}
			}

			return new Rectangle(X, Y, Taille, Taille);
		}

		private static void DessinerTitre(ContexteRenduWinForms Contexte, Rectangle Barre) {
			OptionsApparence Options = Contexte.Options;
			Rectangle ZoneTitre = CalculerZoneTitre(Contexte, Barre);
			ZoneTitre.Offset(0, Options.DecalageVerticalTitre);

			if(ZoneTitre.Width <= 0 || ZoneTitre.Height <= 0) {
				return;
			}

			TextFormatFlags Flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

			switch(Options.AlignementTitreBarreTitre) {
				case Alignement.Gauche:
					Flags |= TextFormatFlags.Left;
					break;

				case Alignement.Droite:
					Flags |= TextFormatFlags.Right;
					break;

				default:
					Flags |= TextFormatFlags.HorizontalCenter;
					break;
			}

			if(Options.AfficherOmbreTitreBarreTitre) {
				Rectangle Ombre = ZoneTitre;
				Ombre.Offset(1, 1);
				TextRenderer.DrawText(Contexte.Graphique, Contexte.Titre, Contexte.Police, Ombre, ConvertisseurCouleurWinForms.VersWinForms(Options.CouleurOmbreTitreBarreTitre), Flags);
			}

			TextRenderer.DrawText(Contexte.Graphique, Contexte.Titre, Contexte.Police, ZoneTitre, ConvertisseurCouleurWinForms.VersWinForms(Options.CouleurTitreBarreTitre), Flags);
		}

		private static Rectangle CalculerZoneTitre(ContexteRenduWinForms Contexte, Rectangle Barre) {
			OptionsApparence Options = Contexte.Options;

			int GaucheReservee = Barre.Left + Options.MargeGaucheTitreBarreTitre;
			int DroiteReservee = Barre.Right - Options.MargeDroiteTitreBarreTitre;

			foreach(System.Collections.Generic.KeyValuePair<BoutonFenetre, Rectangle> Entree in Contexte.Boutons) {
				Rectangle RectangleBouton = Entree.Value;

				if(RectangleBouton.Right <= Barre.Left + (Barre.Width / 2)) {
					GaucheReservee = Math.Max(GaucheReservee, RectangleBouton.Right + Options.EspacementBoutons + 4);
				}
				else {
					DroiteReservee = Math.Min(DroiteReservee, RectangleBouton.Left - Options.EspacementBoutons - 4);
				}
			}

			Rectangle? RectangleIcone = CalculerRectangleIconeTitre(Contexte, Barre);

			if(RectangleIcone is not null) {
				if(RectangleIcone.Value.Right <= Barre.Left + (Barre.Width / 2)) {
					GaucheReservee = Math.Max(
						GaucheReservee,
						RectangleIcone.Value.Right + Options.MargeGaucheTitreBarreTitre
					);
				}
				else {
					DroiteReservee = Math.Min(
						DroiteReservee,
						RectangleIcone.Value.Left - Options.MargeDroiteTitreBarreTitre
					);
				}
			}

			if(Options.AlignementTitreBarreTitre == Alignement.Centre) {
				int MargeGauche = Math.Max(0, GaucheReservee - Barre.Left);
				int MargeDroite = Math.Max(0, Barre.Right - DroiteReservee);
				int MargeSymetrique = Math.Max(MargeGauche, MargeDroite);

				GaucheReservee = Barre.Left + MargeSymetrique;
				DroiteReservee = Barre.Right - MargeSymetrique;
			}

			int Largeur = Math.Max(0, DroiteReservee - GaucheReservee);
			return new Rectangle(GaucheReservee, Barre.Top, Largeur, Barre.Height);
		}

		private static void DessinerBoutons(ContexteRenduWinForms Contexte) {
			foreach(System.Collections.Generic.KeyValuePair<BoutonFenetre, Rectangle> Entree in Contexte.Boutons) {
				BoutonFenetre Bouton = Entree.Key;
				Rectangle Destination = Entree.Value;
				Image Sprite = ObtenirSprite(Contexte.Theme, Bouton, Contexte.EstAgrandie);
				int Etat = ObtenirEtatSprite(Contexte, Bouton);
				Rectangle Source = DessinPixel.CreerSourceSprite(Sprite, Etat, 3);

				Contexte.Graphique.DrawImage(Sprite, Destination, Source, GraphicsUnit.Pixel);
			}
		}

		private static Image ObtenirSprite(ThemeApparence Theme, BoutonFenetre Bouton, bool EstAgrandie) {
			return Bouton switch {
				BoutonFenetre.Fermer => Theme.Fermeture,
				BoutonFenetre.Reduire => Theme.Reduire,
				_ => EstAgrandie ? Theme.ModeEcranNormal : Theme.ModeEcranPlein
			};
		}

		private static int ObtenirEtatSprite(ContexteRenduWinForms Contexte, BoutonFenetre Bouton) {
			if(!EstActif(Contexte.Options, Bouton)) {
				return 2;
			}

			if(Contexte.BoutonPresse == Bouton || Contexte.BoutonSurvole == Bouton) {
				return 1;
			}

			return 0;
		}

		private static bool EstActif(OptionsApparence Options, BoutonFenetre Bouton) {
			return Bouton switch {
				BoutonFenetre.Fermer => Options.ActiverBoutonFermer,
				BoutonFenetre.Reduire => Options.ActiverBoutonReduire,
				_ => Options.ActiverBoutonAgrandirRestaurer
			};
		}

		private static void DessinerGrip(ContexteRenduWinForms Contexte) {
			if(Contexte.EstAgrandie) {
				return;
			}

			Image Grip = Contexte.Options.UtiliserGripSombre
				? Contexte.Theme.GripDeRedimensionnementSombre
				: Contexte.Theme.GripDeRedimensionnement;

			int MargeDroite = Math.Max(0, Contexte.Options.MargeDroiteGripRedimensionnement);
			int MargeBas = Math.Max(0, Contexte.Options.MargeBasGripRedimensionnement);

			Rectangle Destination = new(
				Math.Max(0, Contexte.ZoneClient.Width - Grip.Width - MargeDroite),
				Math.Max(0, Contexte.ZoneClient.Height - Grip.Height - MargeBas),
				Grip.Width,
				Grip.Height
			);

			DessinPixel.DessinerImage(Contexte.Graphique, Grip, Destination);
		}
	}
}
