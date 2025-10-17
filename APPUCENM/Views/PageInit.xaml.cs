namespace APPUCENM.Views;

public partial class PageInit : ContentPage
{
    public PageInit()
    {
        InitializeComponent();
    }

    private async void btnprocesar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nombres.Text) ||
                string.IsNullOrWhiteSpace(apellidos.Text) ||
                string.IsNullOrWhiteSpace(telefono.Text) ||
                string.IsNullOrWhiteSpace(correo.Text))
            {
                await DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
                return;
            }

            var persona = new Models.Personas
            {
                Nombres = nombres.Text.Trim(),
                Apellidos = apellidos.Text.Trim(),
                FechaNac = fechanac.Date,
                Telefono = telefono.Text.Trim(),
                Correo = correo.Text.Trim()
            };

            await App.Database.GuardarPersona(persona);

            await DisplayAlert("Éxito", "Persi¿ona registrada con exito..", "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Ocurrió un problema: {ex.Message}", "OK");
        }

    }
}