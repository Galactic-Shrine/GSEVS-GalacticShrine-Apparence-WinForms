#nullable enable
using System;
using GalacticShrine.Configuration;
using GalacticShrine.Configuration.Apparence.Configuration;
using GalacticShrine.Apparence.Themes;

namespace GalacticShrine.Apparence.WinForms.Configuration {

	/**
	 * <summary>
	 *   [FR] Moteur Apparence spécialisé WinForms : il ajoute le chargement des thèmes graphiques au moteur pur.
	 *   [EN] WinForms-specialized Apparence engine: it adds graphical theme loading to the pure engine.
	 * </summary>
	 **/
	public sealed class MoteurApparenceWinForms : IDisposable {

		private bool _EstDispose;

		public OptionsApparence Options { get; private set; }

		public GestionnaireThemes GestionnaireThemes { get; }

		public ThemeApparence ThemeActuel { get; private set; }

		public event EventHandler? ApparenceModifiee;

		public MoteurApparenceWinForms() : this(new OptionsApparence()) { }

		public MoteurApparenceWinForms(OptionsApparence Options) {
			this.Options = Options ?? throw new ArgumentNullException(nameof(Options));
			GestionnaireThemes = new GestionnaireThemes();
			ThemeActuel = GestionnaireThemes.Obtenir(Options.NomDuTheme);
		}

		public void Configurer(OptionsApparence Options) {
			this.Options = Options ?? throw new ArgumentNullException(nameof(Options));
			RechargerTheme();
		}

		public void ChargerConfiguration(string Chemin) {
			Configurer(ConfigurationApparence.ChargerOuCreer(Chemin));
		}

		public void SauvegarderConfiguration(string Chemin) {
			ConfigurationApparence.Sauvegarder(Chemin, Options);
		}

		public void ChangerTheme(string NomDuTheme) {
			Options.NomDuTheme = string.IsNullOrWhiteSpace(NomDuTheme) ? "Sombre" : NomDuTheme.Trim();
			RechargerTheme();
		}

		public void RechargerTheme() {
			ThemeActuel = GestionnaireThemes.Obtenir(Options.NomDuTheme);
			NotifierApparenceModifiee();
		}

		public void Actualiser() {
			NotifierApparenceModifiee();
		}

		private void NotifierApparenceModifiee() {
			ApparenceModifiee?.Invoke(this, EventArgs.Empty);
		}

		public void Dispose() {
			if(_EstDispose) {
				return;
			}

			GestionnaireThemes.Dispose();
			_EstDispose = true;
		}
	}
}
