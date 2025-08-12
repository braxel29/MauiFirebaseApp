using MauiFirebaseApp.Helper;

namespace MauiFirebaseApp.Views;

public partial class LoginPage : ContentPage
{
    // Usuario y contraseña definidos en el código
    private const string UsuarioDefinido = "Admin";
    private const string ContraseñaDefinida = "123";

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (EmailEntry.Text == UsuarioDefinido && PasswordEntry.Text == ContraseñaDefinida)
        {
            await DisplayAlert("Éxito", "Inicio de sesión correcto", "OK");
            Application.Current.MainPage = new NavigationPage(new MauiFirebaseApp.MainPage());
        }
        else
        {
            await DisplayAlert("Error", "Credenciales incorrectas", "OK");
        }
    }
}