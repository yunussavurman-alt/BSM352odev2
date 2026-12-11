using System.Globalization;

namespace ödev2;

public partial class KrediSayfasi : ContentPage
{
    public KrediSayfasi()
    {
        InitializeComponent();
        KrediTuruPicker.SelectedIndex = 0; // Varsayılan olarak İhtiyaç Kredisi seçili gelsin
    }

    // Vade slider'ı değiştikçe ay bilgisini etikete yazar
    private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)Math.Round(e.NewValue);
        VadeLabel.Text = $"{vade} Ay";
    }

    // Hesapla butonuna tıklandığında çalışır
    private async void HesaplaButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            // 1. Boş veya hatalı giriş kontrolü (Validasyon)
            if (KrediTuruPicker.SelectedItem == null)
            {
                await DisplayAlert("Uyarı", "Lütfen bir kredi türü seçiniz.", "Tamam");
                return;
            }

            string tutarYazi = (TutarEntry.Text ?? "").Replace(',', '.');
            string faizYazi = (FaizEntry.Text ?? "").Replace(',', '.');

            if (!double.TryParse(tutarYazi, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
            {
                await DisplayAlert("Hata", "Lütfen 0'dan büyük geçerli bir kredi tutarı giriniz.", "Tamam");
                return;
            }

            if (!double.TryParse(faizYazi, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran <= 0)
            {
                await DisplayAlert("Hata", "Lütfen 0'dan büyük geçerli bir faiz oranı giriniz.", "Tamam");
                return;
            }

            int vade = (int)Math.Round(VadeSlider.Value);
            string krediTuru = KrediTuruPicker.SelectedItem.ToString()!;

            // 2. Kredi türüne göre KKDF ve BSMV oranlarını belirle
            double kkdf = 0;
            double bsmv = 0;

            if (krediTuru == "İhtiyaç Kredisi")
            {
                kkdf = 0.15;
                bsmv = 0.10;
            }
            else if (krediTuru == "Konut Kredisi")
            {
                kkdf = 0;
                bsmv = 0;
            }
            else if (krediTuru == "Taşıt Kredisi")
            {
                kkdf = 0.15;
                bsmv = 0.05;
            }
            else if (krediTuru == "Ticari Kredisi")
            {
                kkdf = 0;
                bsmv = 0.05;
            }

            // 3. Ödevde verilen formüller ile hesaplama
            double brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100);
            double taksit = ((Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1)) * tutar;
            double toplam = taksit * vade;
            double toplamFaiz = toplam - tutar;

            // 4. Sonuçları ekrandaki etiketlere yazdır
            AylikTaksitLabel.Text = $"Aylık Taksit: {taksit:N2} TL";
            ToplamOdemeLabel.Text = $"Toplam Ödeme: {toplam:N2} TL";
            ToplamFaizLabel.Text = $"Toplam Faiz: {toplamFaiz:N2} TL";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Hesaplama sırasında bir hata oluştu: " + ex.Message, "Tamam");
        }
    }
}