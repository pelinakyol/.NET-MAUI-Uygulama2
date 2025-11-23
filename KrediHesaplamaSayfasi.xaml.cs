namespace MobilUygulama.Pages;

public partial class KrediHesaplamaSayfasi : ContentPage
{
    public KrediHesaplamaSayfasi()
    {
        InitializeComponent();
    }

   
    private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        if (LabelVadeDegeri != null)
        {
            int vade = (int)e.NewValue;
            LabelVadeDegeri.Text = $"Seçilen Vade: {vade} Ay";
        }
    }

    
    private async void HesaplaButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            
            if (PickerKrediTuru.SelectedIndex == -1)
            {
                await DisplayAlert("Uyarý", "Lütfen kredi türünü seçiniz!", "Tamam");
                return;
            }

            
            if (string.IsNullOrWhiteSpace(EntryKrediTutari.Text) ||
                !double.TryParse(EntryKrediTutari.Text, out double krediTutari) ||
                krediTutari <= 0)
            {
                await DisplayAlert("Uyarý", "Lütfen geçerli bir kredi tutarý giriniz!", "Tamam");
                return;
            }

            
            if (string.IsNullOrWhiteSpace(EntryFaizOrani.Text) ||
                !double.TryParse(EntryFaizOrani.Text, out double faizOrani) ||
                faizOrani <= 0)
            {
                await DisplayAlert("Uyarý", "Lütfen geçerli bir faiz oraný giriniz!", "Tamam");
                return;
            }

            
            int vade = (int)SliderVade.Value;

            
            double aylikFaizOrani = faizOrani / 100.0 / 12.0;

            
            double BSMV = 0.10;  
            double KKDF = 0.15;  

            
            double brutAylikFaiz = aylikFaizOrani * (1 + BSMV + KKDF);

            
            double taksit = (krediTutari * brutAylikFaiz * Math.Pow(1 + brutAylikFaiz, vade)) /
                           (Math.Pow(1 + brutAylikFaiz, vade) - 1);

            
            double toplamOdeme = taksit * vade;

            
            double toplamFaiz = toplamOdeme - krediTutari;

            
            if (LabelBrutFaiz != null)
                LabelBrutFaiz.Text = $"Brüt Aylýk Faiz Oraný: %{(brutAylikFaiz * 100):F4}";

            if (LabelTaksit != null)
                LabelTaksit.Text = $"Aylýk Taksit: {taksit:F2} TL";

            if (LabelToplam != null)
                LabelToplam.Text = $"Toplam Ödeme: {toplamOdeme:F2} TL";

            if (LabelTutar != null)
                LabelTutar.Text = $"Toplam Faiz: {toplamFaiz:F2} TL";

            
            if (FrameSonuc != null)
                FrameSonuc.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Hesaplama sýrasýnda bir hata oluþtu: {ex.Message}", "Tamam");
        }
    }
}