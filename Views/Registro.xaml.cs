namespace epugaEP1.Views;

public partial class Registro : ContentPage
{
	public Registro(string usuarioIngresado)
	{
		InitializeComponent();
        lblUsuarioConectado.Text = usuarioIngresado;

        double montoInicial = (300 * 0.15);
        txtMontoInicial.Text = montoInicial.ToString();

    }

    private void btnCalcularPagoInicial_Clicked(object sender, EventArgs e)
    {
        double montoInicial = Convert.ToDouble(txtMontoInicial.Text);
        double coutaMensual = (300 - montoInicial)/3;
        double costo = 300 * 0.05;
        double PagoTotal = coutaMensual + costo;
        txtCalculoPagoInicial.Text = PagoTotal.ToString();

    }

    private void btnVerResumen_Clicked(object sender, EventArgs e)
    {
        string nombre = txtNombre.Text;
        string apellido = txtApellido.Text;
        string va = pckVoltiamperio.Items[pckVoltiamperio.SelectedIndex].ToString();
        string fecha = dtaFecha.ToString();
        string ciudad = pckCiudad.Items[pckCiudad.SelectedIndex].ToString();
        string montoInicial = txtMontoInicial.Text;
        string pagoMensual = txtCalculoPagoInicial.Text;

        Navigation.PushAsync(new Resumen(nombre, apellido, va, fecha, ciudad, montoInicial, pagoMensual));
    }
}