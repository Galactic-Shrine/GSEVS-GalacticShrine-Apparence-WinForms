using GalacticShrine.Apparence.WinForms.Convertisseurs;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.WinForms.Tests.Convertisseurs;

public sealed class ConvertisseurCouleurWinFormsTests {

  [Fact(DisplayName = "ConvertisseurCouleurWinForms | VersWinForms | Conserve ARGB")]
  public void ConvertisseurCouleurWinForms_VersWinForms_ConserveArgb() {
    Couleur couleur = new(10, 20, 30, 40);

    System.Drawing.Color resultat = ConvertisseurCouleurWinForms.VersWinForms(couleur);

    Assert.Equal(40, resultat.A);
    Assert.Equal(10, resultat.R);
    Assert.Equal(20, resultat.G);
    Assert.Equal(30, resultat.B);
  }
}
