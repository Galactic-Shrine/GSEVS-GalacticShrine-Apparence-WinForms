#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace GalacticShrine.Apparence.Themes {

	/**
	 * <summary>
	 *   [FR] Gestionnaire responsable du chargement et du cache des thèmes.
	 *   [EN] Manager responsible for loading and caching themes.
	 * </summary>
	 **/
	public sealed class GestionnaireThemes : IDisposable {

		private readonly Dictionary<string, ThemeApparence> _Cache = new(StringComparer.OrdinalIgnoreCase);

		public string CheminThemes { get; set; } = "Themes";

		public ThemeApparence Obtenir(string NomDuTheme) {
			string NomNormalise = NormaliserNomDuTheme(NomDuTheme);

			if(_Cache.TryGetValue(NomNormalise, out ThemeApparence? Theme)) {
				return Theme;
			}

			Theme = Charger(NomNormalise);
			_Cache[NomNormalise] = Theme;
			return Theme;
		}

		public RapportThemeApparence Analyser(string NomDuTheme) {
			return ValidateurThemeApparence.Analyser(Obtenir(NomDuTheme));
		}

		public void Recharger(string NomDuTheme) {
			string NomNormalise = NormaliserNomDuTheme(NomDuTheme);

			if(_Cache.Remove(NomNormalise, out ThemeApparence? Theme)) {
				Theme.Dispose();
			}
		}

		private ThemeApparence Charger(string NomDuTheme) {
			foreach(string Racine in ObtenirRacinesPossibles()) {
				string CheminGsP = Path.Combine(Racine, $"{NomDuTheme}.GsP");

				if(File.Exists(CheminGsP)) {
					try {
						return ThemeApparence.DepuisGsP(CheminGsP, NomDuTheme);
					}
					catch {
						// [FR] On tente ensuite le dossier puis le secours.
						// [EN] Folder and fallback are tried next.
					}
				}

				string CheminDossier = Path.Combine(Racine, NomDuTheme);

				if(Directory.Exists(CheminDossier)) {
					try {
						return new ThemeApparence(CheminDossier, NomDuTheme);
					}
					catch {
						// [FR] On continue vers le secours.
						// [EN] Fallback is tried next.
					}
				}
			}

			return ThemeApparence.Secours(NomDuTheme);
		}

		private IEnumerable<string> ObtenirRacinesPossibles() {
			if(Path.IsPathRooted(CheminThemes)) {
				yield return CheminThemes;
				yield break;
			}

			yield return Path.Combine(AppContext.BaseDirectory, CheminThemes);
			yield return Path.Combine(Environment.CurrentDirectory, CheminThemes);
		}

		public static string NormaliserNomDuTheme(string? NomDuTheme) {
			return string.IsNullOrWhiteSpace(NomDuTheme) ? "Sombre" : NomDuTheme.Trim();
		}

		public void Dispose() {
			foreach(ThemeApparence Theme in _Cache.Values) {
				Theme.Dispose();
			}

			_Cache.Clear();
		}
	}
}
