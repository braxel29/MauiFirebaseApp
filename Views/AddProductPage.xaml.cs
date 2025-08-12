using MauiFirebaseApp.Models;
using MauiFirebaseApp.Helper;
using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Firebase.Storage;
using System.IO;
using System.Threading.Tasks;

namespace MauiFirebaseApp.Views;

public partial class AddProductPage : ContentPage
{
    private string imageUrl = string.Empty; // URL pública de la imagen

    FirebaseHelper firebaseHelper = new FirebaseHelper();

    public AddProductPage()
    {
        InitializeComponent();
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        decimal.TryParse(PrecioEntry.Text, out var precio);
        int.TryParse(StockEntry.Text, out var stock);
        bool disponible = DisponiblePicker.SelectedIndex == 0;

        var producto = new Producto
        {
            Nombre = NombreEntry.Text,
            Potencia = PotenciaEntry.Text,
            Precio = precio,
            Stock = stock,
            Disponible = disponible,
            Categoria = CategoriaEntry.Text,
            Descripcion = DescripcionEntry.Text,
            Dimensiones = DimensionesEntry.Text,
            ImagenUrl = imageUrl 
        };

        await firebaseHelper.AddProducto(producto);
        await DisplayAlert("Éxito", "Producto Agregado", "OK");
        await Navigation.PopAsync();
    }

    private async void OnSelectImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await MediaPicker.PickPhotoAsync();
            if (result != null)
            {
                var stream = await result.OpenReadAsync();
                ProductImage.Source = ImageSource.FromStream(() => stream);
                imageUrl = await UploadImageToFirebase(result.FileName, stream);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo seleccionar la imagen: {ex.Message}", "OK");
        }
    }

    private async Task<string> UploadImageToFirebase(string fileName, Stream stream)
    {
        var storage = new FirebaseStorage("crudfirebase-5f35c.appspot.com");
        var imageUrl = await storage
            .Child("images")
            .Child(fileName)
            .PutAsync(stream);

        return imageUrl; // URL pública de la imagen
    }
}   