#nullable enable
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GalacticShrine.Configuration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Apparence.Themes;

namespace GalacticShrine.Apparence.Rendu.WinForms {

	/**
	 * <summary>
	 *   [FR] Contexte utilisé par le moteur de rendu WinForms.
	 *   [EN] Context used by the WinForms rendering engine.
	 * </summary>
	 **/
	public sealed class ContexteRenduWinForms {

		public Graphics Graphique { get; }

		public Rectangle ZoneClient { get; }

		public ThemeApparence Theme { get; }

		public OptionsApparence Options { get; }

		public string Titre { get; }

		public Font Police { get; }

		public Icon? IconeFormulaire { get; }

		public Image? ImageIconeTitre { get; }

		public bool EstAgrandie { get; }

		public IReadOnlyDictionary<BoutonFenetre, Rectangle> Boutons { get; }

		public BoutonFenetre? BoutonSurvole { get; }

		public BoutonFenetre? BoutonPresse { get; }

		public ContexteRenduWinForms(
			Graphics Graphique,
			Rectangle ZoneClient,
			ThemeApparence Theme,
			OptionsApparence Options,
			string Titre,
			Font Police,
			Icon? IconeFormulaire,
			Image? ImageIconeTitre,
			bool EstAgrandie,
			IReadOnlyDictionary<BoutonFenetre, Rectangle> Boutons,
			BoutonFenetre? BoutonSurvole,
			BoutonFenetre? BoutonPresse
		) {
			this.Graphique = Graphique;
			this.ZoneClient = ZoneClient;
			this.Theme = Theme;
			this.Options = Options;
			this.Titre = Titre;
			this.Police = Police;
			this.IconeFormulaire = IconeFormulaire;
			this.ImageIconeTitre = ImageIconeTitre;
			this.EstAgrandie = EstAgrandie;
			this.Boutons = Boutons;
			this.BoutonSurvole = BoutonSurvole;
			this.BoutonPresse = BoutonPresse;
		}
	}
}
