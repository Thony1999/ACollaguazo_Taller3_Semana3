namespace ACollaguazo_Taller3_Semana3.Views;

public partial class vContacto : ContentPage
{
	public vContacto()
	{
		InitializeComponent();
        dpFecha.MaximumDate = DateTime.Today;
        dpFecha.MinimumDate = DateTime.Today.AddYears(-100);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        string tipo = pkIdentificacion.SelectedItem?.ToString();
        string id = txtIdentificacion.Text?.Trim();
        string nombres = txtNombres.Text?.Trim();
        string apellidos = txtApellidos.Text?.Trim();
        string correo = txtCorreo.Text?.Trim();
        string salarioTexto = txtSalario.Text?.Trim();

        if (string.IsNullOrEmpty(tipo) || string.IsNullOrEmpty(id) ||
            string.IsNullOrEmpty(nombres) || string.IsNullOrEmpty(apellidos))
        {
            await DisplayAlert("Error", "Todos los campos son obligatorios", "OK");
            return;
        }

        if (tipo == "CI" && id.Length != 10)
        {
            await DisplayAlert("Error", "La cédula debe tener 10 dígitos", "OK");
            return;
        }

        if (tipo == "RUC" && id.Length != 13)
        {
            await DisplayAlert("Error", "El RUC debe tener 13 dígitos", "OK");
            return;
        }

        if (!decimal.TryParse(salarioTexto, out decimal salario))
        {
            await DisplayAlert("Error", "El salario debe ser numérico", "OK");
            return;
        }

        // Navegar a la vista de resultados
        await Navigation.PushAsync(new Views.vResultado(
            tipo, id, nombres, apellidos, dpFecha.Date, correo, salario));

    }
}
