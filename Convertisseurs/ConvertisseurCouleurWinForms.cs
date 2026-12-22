#nullable enable
using System.Drawing;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.WinForms.Convertisseurs {

	/**
	 * <summary>
	 *   [FR] Convertit les couleurs Galactic-Shrine vers les couleurs WinForms/System.Drawing.
	 *   [EN] Converts Galactic-Shrine colors to WinForms/System.Drawing colors.
	 * </summary>
	 **/
	public static class ConvertisseurCouleurWinForms {

		public static Color VersWinForms(Couleur Couleur) => Color.FromArgb(Couleur.A, Couleur.R, Couleur.G, Couleur.B);
	}
}
