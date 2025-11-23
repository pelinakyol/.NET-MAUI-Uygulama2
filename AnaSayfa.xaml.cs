namespace MobilUygulama.Pages;

public partial class AnaSayfa : ContentPage
{
    public AnaSayfa()
    {
        InitializeComponent();
    }

    // Hamburger menü açma
    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AnaSayfa");
    }
}