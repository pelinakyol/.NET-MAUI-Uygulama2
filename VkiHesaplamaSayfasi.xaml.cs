namespace MobilUygulama.Pages;

public partial class VkiHesaplamaSayfasi : ContentPage
{
    public VkiHesaplamaSayfasi()
    {
        InitializeComponent();
        VkiHesapla(); 
    }

    
    private void SliderKilo_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        double kilo = e.NewValue;
        LabelKiloDegeri.Text = $"{kilo:F1}";
        VkiHesapla();
    }

    
    private void SliderBoy_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        double boy = e.NewValue;
        LabelBoyDegeri.Text = $"{boy:F1}";
        VkiHesapla();
    }

    
    private void VkiHesapla()
    {
        
        double kilo = SliderKilo.Value;
        double boyCm = SliderBoy.Value;
        double boyM = boyCm / 100.0; 

        
        double vki = kilo / (boyM * boyM);

        
        LabelVkiDegeri.Text = vki.ToString("F2");

        
        string kategori;
        Color renk;

        if (vki < 16)
        {
            kategori = "Ýleri Düzeyde Zayýf";
            renk = Color.FromRgb(220, 53, 69);
        }
        else if (vki >= 16 && vki < 17)
        {
            kategori = "Orta Düzeyde Zayýf";
            renk = Color.FromRgb(255, 193, 7);
        }
        else if (vki >= 17 && vki < 18.5)
        {
            kategori = "Hafif Düzeyde Zayýf";
            renk = Color.FromRgb(255, 235, 59);
        }
        else if (vki >= 18.5 && vki < 25)
        {
            kategori = "Normal";
            renk = Color.FromRgb(40, 167, 69);
        }
        else if (vki >= 25 && vki < 30)
        {
            kategori = "Hafif Þiþman / Fazla Kilolu";
            renk = Color.FromRgb(255, 152, 0);
        }
        else if (vki >= 30 && vki < 35)
        {
            kategori = "1. Derecede Obez";
            renk = Color.FromRgb(255, 87, 34);
        }
        else if (vki >= 35 && vki < 40)
        {
            kategori = "2. Derecede Obez";
            renk = Color.FromRgb(244, 67, 54);
        }
        else // vki >= 40
        {
            kategori = "3. Derecede Obez / Morbid Obez";
            renk = Color.FromRgb(183, 28, 28);
        }

        
        LabelVkiKategori.Text = kategori;
        LabelVkiKategori.TextColor = renk;
    }
}