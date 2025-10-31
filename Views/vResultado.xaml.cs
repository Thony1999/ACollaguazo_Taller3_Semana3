using System.Text;

namespace ACollaguazo_Taller3_Semana3.Views;

public partial class vResultado : ContentPage
{
    private string tipo, identificacion, nombres, apellidos, correo;
    private DateTime fecha;
    private decimal salario, aporteIess;
    public vResultado(string tipo, string identificacion, string nombres, string apellidos, DateTime fecha, string correo, decimal salario)
	{
		InitializeComponent();

        this.tipo = tipo;
        this.identificacion = identificacion;
        this.nombres = nombres;
        this.apellidos = apellidos;
        this.fecha = fecha;
        this.correo = correo;
        this.salario = salario;

        // Cálculo del aporte IESS (9.45%)
        aporteIess = Math.Round(salario * 0.0945m, 2);

        // Mostrar en Labels
        lblTipo.Text = $"Tipo de identificación: {tipo}";
        lblIdentificacion.Text = $"Identificación: {identificacion}";
        lblNombres.Text = $"Nombres: {nombres}";
        lblApellidos.Text = $"Apellidos: {apellidos}";
        lblFecha.Text = $"Fecha de nacimiento: {fecha:d}";
        lblCorreo.Text = $"Correo: {correo}";
        lblSalario.Text = $"Salario: ${salario}";
        lblIess.Text = $"Aporte al IESS (9.45%): ${aporteIess}";
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            string nombreArchivo = $"Contacto_{identificacion}.txt";
            string ruta = Path.Combine(FileSystem.AppDataDirectory, nombreArchivo);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== DATOS DEL CONTACTO ===");
            sb.AppendLine($"Tipo de identificación: {tipo}");
            sb.AppendLine($"Identificación: {identificacion}");
            sb.AppendLine($"Nombres: {nombres}");
            sb.AppendLine($"Apellidos: {apellidos}");
            sb.AppendLine($"Fecha de nacimiento: {fecha:d}");
            sb.AppendLine($"Correo: {correo}");
            sb.AppendLine($"Salario: ${salario}");
            sb.AppendLine($"Aporte IESS: ${aporteIess}");
            sb.AppendLine("==========================");

            File.WriteAllText(ruta, sb.ToString());

            await DisplayAlert("Exportado", $"Archivo guardado en:\n{ruta}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo exportar: {ex.Message}", "OK");
        }
    }
}