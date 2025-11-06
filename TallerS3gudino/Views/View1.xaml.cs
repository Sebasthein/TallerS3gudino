using TallerS3gudino.Models;

namespace TallerS3gudino.Views;

public partial class View1 : ContentPage
{
    public View1()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var contact = new TallerS3gudino.Models.Contact
        {
            IdentificationType = IdentificationPicker.SelectedItem?.ToString(),
            CI = CIEntry.Text,
            RUC = RUCEntry.Text,
            Pasaporte = PasaporteEntry.Text,
            Nombres = NombresEntry.Text,
            Apellidos = ApellidosEntry.Text,
            Fecha = FechaPicker.Date,
            Correo = CorreoEntry.Text,
            Salario = decimal.TryParse(SalarioEntry.Text, out var salario) ? salario : 0
        };

        // Basic validation
        if (string.IsNullOrWhiteSpace(contact.IdentificationType))
        {
            await DisplayAlert("Error", "Seleccione un tipo de identificación", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.CI) || contact.CI.Length != 10 || !contact.CI.All(char.IsDigit))
        {
            await DisplayAlert("Error", "CI debe tener exactamente 10 dígitos", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.RUC) || contact.RUC.Length != 13 || !contact.RUC.All(char.IsDigit))
        {
            await DisplayAlert("Error", "RUC debe tener exactamente 13 dígitos", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.Pasaporte))
        {
            await DisplayAlert("Error", "Pasaporte es requerido", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.Nombres))
        {
            await DisplayAlert("Error", "Nombres es requerido", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.Apellidos))
        {
            await DisplayAlert("Error", "Apellidos es requerido", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.Correo) || !contact.Correo.Contains("@"))
        {
            await DisplayAlert("Error", "Correo inválido", "OK");
            return;
        }

        if (contact.Salario <= 0)
        {
            await DisplayAlert("Error", "Salario debe ser mayor a 0", "OK");
            return;
        }

        // Navigate to View2 with contact data
        await Navigation.PushAsync(new View2(contact));
    }
}