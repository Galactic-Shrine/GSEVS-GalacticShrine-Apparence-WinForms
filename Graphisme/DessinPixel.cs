#nullable enable
using System.Drawing;
using System.Drawing.Drawing2D;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Outils de dessin pixel-perfect.
	 *   [EN] Pixel-perfect drawing helpers.
	 * </summary>
	 **/
	public static class DessinPixel {

		public static void Configurer(Graphics Graphique) {
			Graphique.CompositingMode = CompositingMode.SourceOver;
			Graphique.CompositingQuality = CompositingQuality.HighSpeed;
			Graphique.InterpolationMode = InterpolationMode.NearestNeighbor;
			Graphique.PixelOffsetMode = PixelOffsetMode.Half;
			Graphique.SmoothingMode = SmoothingMode.None;
		}

		public static void DessinerTuile(Graphics Graphique, Image Image, Rectangle Destination) {
			if(Destination.Width <= 0 || Destination.Height <= 0) {
				return;
			}

			using TextureBrush Brosse = new(Image, WrapMode.Tile);
			Brosse.TranslateTransform(Destination.X, Destination.Y);
			Graphique.FillRectangle(Brosse, Destination);
		}

		public static void DessinerImage(Graphics Graphique, Image Image, Rectangle Destination) {
			if(Destination.Width <= 0 || Destination.Height <= 0) {
				return;
			}

			Graphique.DrawImage(Image, Destination);
		}

		/**
		 * <summary>
		 *   [FR] Détermine si un sprite multi-états est vertical.
		 *   [EN] Determines whether a multi-state sprite is vertical.
		 * </summary>
		 **/
		public static bool EstSpriteVertical(Image Sprite, int NombreEtats = 3) {
			return Sprite.Height % NombreEtats == 0 &&
				(Sprite.Width % NombreEtats != 0 || Sprite.Height > Sprite.Width);
		}

		/**
		 * <summary>
		 *   [FR] Calcule la taille exacte d'un état de sprite, horizontal ou vertical.
		 *   [EN] Computes the exact size of a sprite state, horizontal or vertical.
		 * </summary>
		 **/
		public static Size ObtenirTailleEtatSprite(Image Sprite, int NombreEtats = 3) {
			if(EstSpriteVertical(Sprite, NombreEtats)) {
				return new Size(Sprite.Width, System.Math.Max(1, Sprite.Height / NombreEtats));
			}

			return new Size(System.Math.Max(1, Sprite.Width / NombreEtats), Sprite.Height);
		}

		/**
		 * <summary>
		 *   [FR] Crée le rectangle source d'un sprite multi-états, horizontal ou vertical.
		 *   [EN] Creates the source rectangle of a multi-state sprite, horizontal or vertical.
		 * </summary>
		 **/
		public static Rectangle CreerSourceSprite(Image Sprite, int Index, int NombreEtats = 3) {
			int IndexLimite = System.Math.Max(0, System.Math.Min(Index, NombreEtats - 1));

			if(EstSpriteVertical(Sprite, NombreEtats)) {
				int Hauteur = System.Math.Max(1, Sprite.Height / NombreEtats);
				return new Rectangle(0, IndexLimite * Hauteur, Sprite.Width, Hauteur);
			}

			int Largeur = System.Math.Max(1, Sprite.Width / NombreEtats);
			return new Rectangle(IndexLimite * Largeur, 0, Largeur, Sprite.Height);
		}

		public static Rectangle CreerSourceSpriteHorizontal(Image Sprite, int Index, int NombreEtats = 3) {
			int Largeur = System.Math.Max(1, Sprite.Width / NombreEtats);
			int IndexLimite = System.Math.Max(0, System.Math.Min(Index, NombreEtats - 1));

			return new Rectangle(IndexLimite * Largeur, 0, Largeur, Sprite.Height);
		}
	}
}
