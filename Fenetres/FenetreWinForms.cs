#nullable enable
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GalacticShrine.Configuration;
using GalacticShrine.Apparence.WinForms.Configuration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Apparence.Rendu.WinForms;
using GalacticShrine.Apparence.Themes;

namespace GalacticShrine.Apparence.Fenetres {

	/**
	 * <summary>
	 *   [FR] Fenêtre WinForms concrète utilisant le moteur d'apparence.
	 *   [EN] Concrete WinForms window using the appearance engine.
	 * </summary>
	 **/
	public class FenetreWinForms : Form {

		private const int WmNcHitTest = 0x0084;
		private const int HtClient = 1;
		private const int HtCaption = 2;
		private const int HtLeft = 10;
		private const int HtRight = 11;
		private const int HtTop = 12;
		private const int HtTopLeft = 13;
		private const int HtTopRight = 14;
		private const int HtBottom = 15;
		private const int HtBottomLeft = 16;
		private const int HtBottomRight = 17;

		[DllImport("user32.dll")]
		private static extern bool ReleaseCapture();

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr Hwnd, int Msg, int WParam, int LParam);

		private readonly RenduWinForms _Rendu;
		private readonly Dictionary<BoutonFenetre, Rectangle> _RectanglesBoutons;
		private MoteurApparenceWinForms _MoteurApparence;
		private Rectangle _AncienBoundsNormal;
		private bool _EstAgrandissementPersonnalise;
		private BoutonFenetre? _BoutonSurvole;
		private BoutonFenetre? _BoutonPresse;
		private Image? _ImageIconeTitre;

		public MoteurApparenceWinForms MoteurApparence => _MoteurApparence;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Image? ImageIconeTitre {
			get => _ImageIconeTitre;
			set {
				_ImageIconeTitre = value;
				Invalidate();
			}
		}

		public string SourceThemeActuel => _MoteurApparence.ThemeActuel.Source.ToString();

		private bool EstAgrandie => WindowState == FormWindowState.Maximized || _EstAgrandissementPersonnalise;

		public FenetreWinForms() {
			_Rendu = new RenduWinForms();
			_RectanglesBoutons = new Dictionary<BoutonFenetre, Rectangle>();
			_MoteurApparence = new MoteurApparenceWinForms();
			_MoteurApparence.ApparenceModifiee += GererApparenceModifiee;

			SetStyle(
				ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer |
				ControlStyles.ResizeRedraw |
				ControlStyles.UserPaint,
				true
			);

			FormBorderStyle = FormBorderStyle.None;
			StartPosition = FormStartPosition.CenterScreen;
			DoubleBuffered = true;
			KeyPreview = true;
			Text = "GalacticShrine.Apparence";

			PositionnerBoutons();
			MettreAJourRegion();
		}

		public void UtiliserMoteur(MoteurApparenceWinForms Moteur) {
			ArgumentNullException.ThrowIfNull(Moteur);

			if(ReferenceEquals(_MoteurApparence, Moteur)) {
				return;
			}

			_MoteurApparence.ApparenceModifiee -= GererApparenceModifiee;
			_MoteurApparence = Moteur;
			_MoteurApparence.ApparenceModifiee += GererApparenceModifiee;
			GererApparenceModifiee(this, EventArgs.Empty);
		}

		public void BasculerAgrandissement() {
			if(EstAgrandie) {
				_EstAgrandissementPersonnalise = false;
				Bounds = _AncienBoundsNormal;
				MettreAJourRegion();
				Invalidate();
				return;
			}

			_AncienBoundsNormal = Bounds;
			_EstAgrandissementPersonnalise = true;

			Screen Ecran = Screen.FromControl(this);
			Bounds = Ecran.WorkingArea;
			MettreAJourRegion();
			Invalidate();
		}

		protected override void Dispose(bool Disposing) {
			if(Disposing) {
				_MoteurApparence.ApparenceModifiee -= GererApparenceModifiee;
				_MoteurApparence.Dispose();
				_ImageIconeTitre?.Dispose();
			}

			base.Dispose(Disposing);
		}

		protected override void OnPaint(PaintEventArgs E) {
			base.OnPaint(E);

			ContexteRenduWinForms Contexte = new(
				E.Graphics,
				ClientRectangle,
				_MoteurApparence.ThemeActuel,
				_MoteurApparence.Options,
				Text,
				Font,
				Icon,
				ImageIconeTitre,
				EstAgrandie,
				_RectanglesBoutons,
				_BoutonSurvole,
				_BoutonPresse
			);

			_Rendu.Dessiner(Contexte);
		}

		protected override void OnResize(EventArgs E) {
			base.OnResize(E);

			PositionnerBoutons();
			MettreAJourRegion();
			Invalidate();
		}

		protected override void OnTextChanged(EventArgs E) {
			base.OnTextChanged(E);
			Invalidate();
		}

		protected override void OnMouseMove(MouseEventArgs E) {
			base.OnMouseMove(E);

			BoutonFenetre? NouveauBouton = ObtenirBouton(E.Location);

			if(NouveauBouton == _BoutonSurvole) {
				return;
			}

			_BoutonSurvole = NouveauBouton;
			Invalidate();
		}

		protected override void OnMouseLeave(EventArgs E) {
			base.OnMouseLeave(E);

			if(_BoutonSurvole is not null || _BoutonPresse is not null) {
				_BoutonSurvole = null;
				_BoutonPresse = null;
				Invalidate();
			}
		}

		protected override void OnMouseDown(MouseEventArgs E) {
			base.OnMouseDown(E);

			if(E.Button != MouseButtons.Left) {
				return;
			}

			BoutonFenetre? Bouton = ObtenirBouton(E.Location);

			if(Bouton is not null) {
				_BoutonPresse = Bouton;
				Invalidate();
				return;
			}

			if(EstDansBarreTitre(E.Location)) {
				if(E.Clicks >= 2) {
					BasculerAgrandissement();
					return;
				}

				ReleaseCapture();
				SendMessage(Handle, 0xA1, HtCaption, 0);
			}
		}

		protected override void OnMouseUp(MouseEventArgs E) {
			base.OnMouseUp(E);

			BoutonFenetre? BoutonPresse = _BoutonPresse;
			_BoutonPresse = null;

			if(E.Button == MouseButtons.Left && BoutonPresse is not null && ObtenirBouton(E.Location) == BoutonPresse) {
				ExecuterBouton(BoutonPresse.Value);
			}

			Invalidate();
		}

		protected override void WndProc(ref Message M) {
			if(M.Msg == WmNcHitTest && !EstAgrandie) {
				base.WndProc(ref M);

				if((int)M.Result == HtClient) {
					Point PointEcran = new(M.LParam.ToInt32());
					Point PointClient = PointToClient(PointEcran);
					M.Result = (IntPtr)CalculerHitTest(PointClient);
				}

				return;
			}

			base.WndProc(ref M);
		}

		private void GererApparenceModifiee(object? Sender, EventArgs E) {
			PositionnerBoutons();
			MettreAJourRegion();
			Invalidate();
		}

		private void PositionnerBoutons() {
			_RectanglesBoutons.Clear();

			OptionsApparence Options = _MoteurApparence.Options;

			if(!Options.AfficherBarreTitre) {
				return;
			}

			List<BoutonFenetre> Boutons = new();

			if(Options.PositionBoutonsBarreTitre == Cote.Gauche) {
				if(Options.AfficherBoutonReduire) {
					Boutons.Add(BoutonFenetre.Reduire);
				}

				if(Options.AfficherBoutonAgrandirRestaurer) {
					Boutons.Add(BoutonFenetre.AgrandirRestaurer);
				}

				if(Options.AfficherBoutonFermer) {
					Boutons.Add(BoutonFenetre.Fermer);
				}

				int X = Options.MargeGaucheBoutons;

				foreach(BoutonFenetre Bouton in Boutons) {
					Size Taille = ObtenirTailleBouton(Bouton);
					_RectanglesBoutons[Bouton] = new Rectangle(X, Options.MargeHautBoutons, Taille.Width, Taille.Height);
					X += Taille.Width + Options.EspacementBoutons;
				}

				return;
			}

			if(Options.AfficherBoutonFermer) {
				Boutons.Add(BoutonFenetre.Fermer);
			}

			if(Options.AfficherBoutonAgrandirRestaurer) {
				Boutons.Add(BoutonFenetre.AgrandirRestaurer);
			}

			if(Options.AfficherBoutonReduire) {
				Boutons.Add(BoutonFenetre.Reduire);
			}

			int PositionX = ClientSize.Width - Options.MargeDroiteBoutons;

			foreach(BoutonFenetre Bouton in Boutons) {
				Size Taille = ObtenirTailleBouton(Bouton);
				PositionX -= Taille.Width;
				_RectanglesBoutons[Bouton] = new Rectangle(PositionX, Options.MargeHautBoutons, Taille.Width, Taille.Height);
				PositionX -= Options.EspacementBoutons;
			}
		}

		private Size ObtenirTailleBouton(BoutonFenetre Bouton) {
			Image Sprite = Bouton switch {
				BoutonFenetre.Fermer => _MoteurApparence.ThemeActuel.Fermeture,
				BoutonFenetre.Reduire => _MoteurApparence.ThemeActuel.Reduire,
				_ => EstAgrandie ? _MoteurApparence.ThemeActuel.ModeEcranNormal : _MoteurApparence.ThemeActuel.ModeEcranPlein
			};

			return DessinPixel.ObtenirTailleEtatSprite(Sprite, 3);
		}

		private BoutonFenetre? ObtenirBouton(Point Position) {
			foreach(KeyValuePair<BoutonFenetre, Rectangle> Entree in _RectanglesBoutons) {
				if(Entree.Value.Contains(Position) && EstBoutonActif(Entree.Key)) {
					return Entree.Key;
				}
			}

			return null;
		}

		private bool EstBoutonActif(BoutonFenetre Bouton) {
			OptionsApparence Options = _MoteurApparence.Options;

			return Bouton switch {
				BoutonFenetre.Fermer => Options.ActiverBoutonFermer,
				BoutonFenetre.Reduire => Options.ActiverBoutonReduire,
				_ => Options.ActiverBoutonAgrandirRestaurer
			};
		}

		private void ExecuterBouton(BoutonFenetre Bouton) {
			switch(Bouton) {
				case BoutonFenetre.Fermer:
					Close();
					break;

				case BoutonFenetre.Reduire:
					WindowState = FormWindowState.Minimized;
					break;

				case BoutonFenetre.AgrandirRestaurer:
					BasculerAgrandissement();
					break;
			}
		}

		private bool EstDansBarreTitre(Point Position) {
			return _MoteurApparence.Options.AfficherBarreTitre &&
				Position.Y >= 0 &&
				Position.Y <= _MoteurApparence.ThemeActuel.HauteurBarreTitre;
		}

		private int CalculerHitTest(Point PointClient) {
			int Bordure = Math.Max(4, _MoteurApparence.ThemeActuel.TailleBordure + 2);
			bool Gauche = PointClient.X <= Bordure;
			bool Droite = PointClient.X >= ClientSize.Width - Bordure;
			bool Haut = PointClient.Y <= Bordure;
			bool Bas = PointClient.Y >= ClientSize.Height - Bordure;

			if(Gauche && Haut) {
				return HtTopLeft;
			}

			if(Droite && Haut) {
				return HtTopRight;
			}

			if(Gauche && Bas) {
				return HtBottomLeft;
			}

			if(Droite && Bas) {
				return HtBottomRight;
			}

			if(Gauche) {
				return HtLeft;
			}

			if(Droite) {
				return HtRight;
			}

			if(Haut) {
				return HtTop;
			}

			if(Bas) {
				return HtBottom;
			}

			return HtClient;
		}

		private void MettreAJourRegion() {
			if(!IsHandleCreated && !DesignMode) {
				return;
			}

			bool CoinsArrondis = _MoteurApparence.Options.CoinsArrondis && !EstAgrandie;

			if(!CoinsArrondis) {
				Region = null;
				return;
			}

			Region = CreerRegionDepuisTheme();
		}

		private Region CreerRegionDepuisTheme() {
			ThemeApparence Theme = _MoteurApparence.ThemeActuel;
			OptionsApparence Options = _MoteurApparence.Options;
			int Type = Math.Clamp(Options.TypeBarreTitre, 1, 3) - 1;

			Image CoinHautGauche = Options.AfficherBarreTitre
				? Theme.BorduresArrondiGaucheBarreTitre[Type]
				: Theme.BordureArrondiHautGauche;

			Image CoinHautDroite = Options.AfficherBarreTitre
				? Theme.BorduresArrondiDroiteBarreTitre[Type]
				: Theme.BordureArrondiHautDroite;

			Image CoinBasGauche = Theme.BordureArrondiBasGauche;
			Image CoinBasDroite = Theme.BordureArrondiBasDroite;

			Region RegionFenetre = new();
			RegionFenetre.MakeEmpty();

			int HauteurHaut = Math.Max(CoinHautGauche.Height, CoinHautDroite.Height);
			int HauteurBas = Math.Max(CoinBasGauche.Height, CoinBasDroite.Height);

			AjouterRectangleRegion(RegionFenetre, new Rectangle(CoinHautGauche.Width, 0, Width - CoinHautGauche.Width - CoinHautDroite.Width, HauteurHaut));
			AjouterRectangleRegion(RegionFenetre, new Rectangle(0, HauteurHaut, Width, Height - HauteurHaut - HauteurBas));
			AjouterRectangleRegion(RegionFenetre, new Rectangle(CoinBasGauche.Width, Height - HauteurBas, Width - CoinBasGauche.Width - CoinBasDroite.Width, HauteurBas));

			int SeuilAlpha = Math.Clamp(Options.SeuilAlphaCoinsArrondis, 0, 255);

			AjouterImageAlphaRegion(RegionFenetre, CoinHautGauche, 0, 0, SeuilAlpha);
			AjouterImageAlphaRegion(RegionFenetre, CoinHautDroite, Width - CoinHautDroite.Width, 0, SeuilAlpha);
			AjouterImageAlphaRegion(RegionFenetre, CoinBasGauche, 0, Height - CoinBasGauche.Height, SeuilAlpha);
			AjouterImageAlphaRegion(RegionFenetre, CoinBasDroite, Width - CoinBasDroite.Width, Height - CoinBasDroite.Height, SeuilAlpha);

			return RegionFenetre;
		}

		private static void AjouterRectangleRegion(Region RegionFenetre, Rectangle Rectangle) {
			if(Rectangle.Width <= 0 || Rectangle.Height <= 0) {
				return;
			}

			RegionFenetre.Union(Rectangle);
		}

		private static void AjouterImageAlphaRegion(Region RegionFenetre, Image Image, int DecalageX, int DecalageY, int SeuilAlpha) {
			using Bitmap Bitmap = new(Image);

			for(int Y = 0; Y < Bitmap.Height; Y++) {
				int DebutSegment = -1;

				for(int X = 0; X < Bitmap.Width; X++) {
					bool PixelVisible = Bitmap.GetPixel(X, Y).A >= SeuilAlpha;

					if(PixelVisible && DebutSegment < 0) {
						DebutSegment = X;
					}

					if((!PixelVisible || X == Bitmap.Width - 1) && DebutSegment >= 0) {
						int FinSegment = PixelVisible && X == Bitmap.Width - 1 ? X + 1 : X;
						RegionFenetre.Union(new Rectangle(DecalageX + DebutSegment, DecalageY + Y, FinSegment - DebutSegment, 1));
						DebutSegment = -1;
					}
				}
			}
		}
	}
}
