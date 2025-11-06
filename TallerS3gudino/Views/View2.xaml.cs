using TallerS3gudino.Models;

namespace TallerS3gudino.Views;

public partial class View2 : ContentPage
{
    private TallerS3gudino.Models.Contact _contact;

    public View2(TallerS3gudino.Models.Contact contact)
    {
        InitializeComponent();
        _contact = contact;
        LoadContactData();
    }

    private void LoadContactData()
    {
        IdentificationTypeLabel.Text = $"Tipo de Identificación: {_contact.IdentificationType}";
        CILabel.Text = $"CI: {_contact.CI}";
        RUCLabel.Text = $"RUC: {_contact.RUC}";
        PasaporteLabel.Text = $"Pasaporte: {_contact.Pasaporte}";
        NombresLabel.Text = $"Nombres: {_contact.Nombres}";
        ApellidosLabel.Text = $"Apellidos: {_contact.Apellidos}";
        FechaLabel.Text = $"Fecha: {_contact.Fecha.ToShortDateString()}";
        CorreoLabel.Text = $"Correo: {_contact.Correo}";
        SalarioLabel.Text = $"Salario: {_contact.Salario:C}";

        // Calculate IESS contribution (assuming 9.45% for employee)
        decimal iessContribution = _contact.Salario * 0.0945m;
        IESSLabel.Text = $"Aporte IESS: {iessContribution:C}";
    }

    private async void OnExportClicked(object sender, EventArgs e)
    {
        try
        {
            var fileName = $"contact_{_contact.Nombres}_{_contact.Apellidos}.txt";
            var filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

            var content = $"Tipo de Identificación: {_contact.IdentificationType}\n" +
                         $"CI: {_contact.CI}\n" +
                         $"RUC: {_contact.RUC}\n" +
                         $"Pasaporte: {_contact.Pasaporte}\n" +
                         $"Nombres: {_contact.Nombres}\n" +
                         $"Apellidos: {_contact.Apellidos}\n" +
                         $"Fecha: {_contact.Fecha.ToShortDateString()}\n" +
                         $"Correo: {_contact.Correo}\n" +
                         $"Salario: {_contact.Salario:C}\n" +
                         $"Aporte IESS: {_contact.Salario * 0.0945m:C}";

            await File.WriteAllTextAsync(filePath, content);
            await DisplayAlert("Éxito", $"Archivo exportado a: {filePath}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error al exportar: {ex.Message}", "OK");
        }
    }
}