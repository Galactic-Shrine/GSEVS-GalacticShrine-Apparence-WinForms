#nullable enable
using System;
using System.Drawing;
using ImageGsI = GalacticShrine.Images.Image;
using GalacticShrine.Enumerations.Images;
using GalacticShrine.Exceptions;
using GalacticShrine.Structure;
using GalacticShrine.Images;

namespace GalacticShrine.Apparence.WinForms.Convertisseurs {

	/**
	 * <summary>
	 *   [FR] Convertit les images internes Galactic-Shrine vers System.Drawing pour l'adaptateur WinForms.
	 *   [EN] Converts internal Galactic-Shrine images to System.Drawing for the WinForms adapter.
	 * </summary>
	 **/
	public static class ConvertisseurImageWinForms {

		public static Bitmap VersBitmap(ImageGsI Image) {

			if(Image is null) {

				throw new GsArgumentNulException(nameof(Image));
			}

			Bitmap Bitmap = new(Image.Largeur, Image.Hauteur, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

			for(int Y = 0; Y < Image.Hauteur; Y++) {

				for(int X = 0; X < Image.Largeur; X++) {

					Couleur Couleur = Image.LirePixel(X, Y);
					Bitmap.SetPixel(X, Y, Color.FromArgb(Couleur.A, Couleur.R, Couleur.G, Couleur.B));
				}
			}

			return Bitmap;
		}

		public static ImageGsI DepuisBitmap(Bitmap Bitmap) {

			if(Bitmap is null) {

				throw new GsArgumentNulException(nameof(Bitmap));
			}

			ImageGsI Image = new(Bitmap.Width, Bitmap.Height, FormatPixel.Rgba32);

			for(int Y = 0; Y < Bitmap.Height; Y++) {

				for(int X = 0; X < Bitmap.Width; X++) {

					Color Couleur = Bitmap.GetPixel(X, Y);
					Image.DefinirPixel(X, Y, new Couleur(Couleur.R, Couleur.G, Couleur.B, Couleur.A));
				}
			}

			return Image;
		}
	}
}
