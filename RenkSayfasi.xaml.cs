using Microsoft.Maui.Platform;

namespace ödev2;

public partial class RenkSayfasi : ContentPage
{
    Random rastgele = new Random();

    public RenkSayfasi()
    {
        InitializeComponent();
        RengiGuncelle();
    }

    // Slider'lar hareket ettikçe arka planı ve HEX kodunu günceller
    private void RenkSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        int r = (int)KirmiziSlider.Value;
        int g = (int)YesilSlider.Value;
        int b = (int)MaviSlider.Value;

        KirmiziLabel.Text = r.ToString();
        YesilLabel.Text = g.ToString();
        MaviLabel.Text = b.ToString();

        // RGB değerlerini #RRGGBB formatına çevirme
        string renk_kodu = $"#{r:X2}{g:X2}{b:X2}";
        RenkKoduLabel.Text = renk_kodu;

        // Sayfanın arka plan rengini dinamik değiştirme
        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    // Renk kodunu panoya kopyalar
    private async void KopyalaButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            string renk_kodu = RenkKoduLabel.Text;
            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Kopyalama başarısız: " + ex.Message, "Tamam");
        }
    }

    // Slider'lara 0-255 arası rastgele değer atar
    private void RastgeleButton_Clicked(object sender, EventArgs e)
    {
        KirmiziSlider.Value = rastgele.Next(0, 256);
        YesilSlider.Value = rastgele.Next(0, 256);
        MaviSlider.Value = rastgele.Next(0, 256);
    }
}