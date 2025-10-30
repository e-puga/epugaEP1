using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace epugaEP1.Views;

public partial class Resumen : ContentPage
{
	public Resumen(string nombre, string apellido, string va, string fecha, string ciudad, string montoInicial, string pagoMensual)
	{
		InitializeComponent();
        lblNombre.Text = nombre;
        lblApellido.Text = apellido;
        lblVA.Text = va;
        lblFecha.Text = fecha;
        lblCiudad.Text = ciudad;
        lblMontoInicial.Text = montoInicial;
        lblCuotaMensual.Text = pagoMensual;
        double pagoTotal = Convert.ToDouble(montoInicial) + (Convert.ToDouble(pagoMensual) * 3);
        lblPagoTotal.Text = pagoTotal.ToString();

    }

    private void btnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Login());
    }
}