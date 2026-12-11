namespace ödev2;

public partial class VkiSayfasi : ContentPage
{
    public VkiSayfasi()
    {
        InitializeComponent();
        HesaplaVki(); // Sayfa ilk açıldığında başlangıç değerini hesapla
    }

    // Kilo veya Boy slider'ı değiştikçe anlık olarak çalışır
    private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        HesaplaVki();
    }

    private void HesaplaVki()
    {
        double kilo = Math.Round(KiloSlider.Value, 1);
        double boyCm = Math.Round(BoySlider.Value, 1);

        KiloLabel.Text = $"{kilo} kg";
        BoyLabel.Text = $"{boyCm} cm";

        // Sıfıra bölme hatasını önlemek için validasyon kontrolü
        if (boyCm <= 0) return;

        // Santimetreyi metreye çeviriyoruz (Örn: 170 cm -> 1.70 m)
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        VkiSonucLabel.Text = $"VKİ: {vki:F2}";

        // Ödev tablosundaki aralıklara göre durum belirleme
        if (vki < 16)
        {
            VkiDurumLabel.Text = "İleri Düzeyde Zayıf";
            VkiDurumLabel.TextColor = Colors.DarkRed;
        }
        else if (vki < 17)
        {
            VkiDurumLabel.Text = "Orta Düzeyde Zayıf";
            VkiDurumLabel.TextColor = Colors.OrangeRed;
        }
        else if (vki < 18.5)
        {
            VkiDurumLabel.Text = "Hafif Düzeyde Zayıf";
            VkiDurumLabel.TextColor = Colors.DarkOrange;
        }
        else if (vki < 25)
        {
            VkiDurumLabel.Text = "Normal Kilolu";
            VkiDurumLabel.TextColor = Colors.Green;
        }
        else if (vki < 30)
        {
            VkiDurumLabel.Text = "Hafif Şişman / Fazla Kilolu";
            VkiDurumLabel.TextColor = Colors.Goldenrod;
        }
        else if (vki < 35)
        {
            VkiDurumLabel.Text = "1. Derecede Obez";
            VkiDurumLabel.TextColor = Colors.OrangeRed;
        }
        else if (vki < 40)
        {
            VkiDurumLabel.Text = "2. Derecede Obez";
            VkiDurumLabel.TextColor = Colors.Red;
        }
        else
        {
            VkiDurumLabel.Text = "3. Derecede Obez / Morbid Obez";
            VkiDurumLabel.TextColor = Colors.DarkRed;
        }
    }
}