namespace MobilUygulama.Pages;

public partial class RenkSecimiSayfasi : ContentPage
{
    public RenkSecimiSayfasi()
    {
        InitializeComponent();
        RenkGuncelle(); 
    }

   
    private void RenkDegisti(object sender, ValueChangedEventArgs e)
    {
        
        LabelKirmiziDeger.Text = ((int)SliderKirmizi.Value).ToString();
        LabelYesilDeger.Text = ((int)SliderYesil.Value).ToString();
        LabelMaviDeger.Text = ((int)SliderMavi.Value).ToString();

        
        RenkGuncelle();
    }

    
    private void RenkGuncelle()
    {
        
        int r = (int)SliderKirmizi.Value;
        int g = (int)SliderYesil.Value;
        int b = (int)SliderMavi.Value;

        
        Color renk = Color.FromRgb(r, g, b);

        
        FrameRenkOnizleme.BackgroundColor = renk;

        
        string hexKod = $"#{r:X2}{g:X2}{b:X2}";
        LabelRenkKodu.Text = hexKod;

        
        double parlaklik = (r * 299 + g * 587 + b * 114) / 1000.0;

        
        LabelRenkKodu.TextColor = parlaklik > 128 ? Colors.Black : Colors.White;
    }

    
    private async void KopyalaButton_Clicked(object sender, EventArgs e)
    {
        
        string renkKodu = LabelRenkKodu.Text;
        await Clipboard.SetTextAsync(renkKodu);

        
        await DisplayAlert("Kopyalandý", $"{renkKodu} panoya kopyalandý!", "Tamam");
    }

    
    private void RastgeleButton_Clicked(object sender, EventArgs e)
    {
        
        Random random = new Random();

        
        SliderKirmizi.Value = random.Next(0, 256);
        SliderYesil.Value = random.Next(0, 256);
        SliderMavi.Value = random.Next(0, 256);

        
    }
}