using System.Drawing;
using GalacticShrine.Apparence.WinForms.Convertisseurs;
using ImageGsI = GalacticShrine.Images.Image;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.WinForms.Tests.Convertisseurs;

public sealed class ConvertisseurImageWinFormsTests {

  [Fact(DisplayName = "ConvertisseurImageWinForms | VersBitmap | Conserve Les Pixels")]
  public void ConvertisseurImageWinForms_VersBitmap_ConserveLesPixels() {
    ImageGsI image = new(1, 1);
    image.DefinirPixel(0, 0, new Couleur(1, 2, 3, 4));

    using Bitmap bitmap = ConvertisseurImageWinForms.VersBitmap(image);
    Color pixel = bitmap.GetPixel(0, 0);

    Assert.Equal(4, pixel.A);
    Assert.Equal(1, pixel.R);
    Assert.Equal(2, pixel.G);
    Assert.Equal(3, pixel.B);
  }

  [Fact(DisplayName = "ConvertisseurImageWinForms | DepuisBitmap | Conserve Les Pixels")]
  public void ConvertisseurImageWinForms_DepuisBitmap_ConserveLesPixels() {
    using Bitmap bitmap = new(1, 1);
    bitmap.SetPixel(0, 0, Color.FromArgb(8, 5, 6, 7));

    ImageGsI image = ConvertisseurImageWinForms.DepuisBitmap(bitmap);
    Couleur pixel = image.LirePixel(0, 0);

    Assert.Equal(new Couleur(5, 6, 7, 8), pixel);
  }
}
