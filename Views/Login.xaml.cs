namespace epugaEP1.Views;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private void btnAcercaDe_Clicked(object sender, EventArgs e)
    {
        DisplayAlert("Acerca de", "Este programa fue desarrollado por Eduardo Puga", "Cerrar");
    }

    private void btnIniciarSesion_Clicked(object sender, EventArgs e)
    {
        string[,] usuarios = new string[3, 2]
        {
        { "estudiante2025", "moviles" },
        { "uisrael", "2025" },
        { "sistemas", "2025_1" }
        };


        if (txtUsuario.Text.Length == 0 || txtContrasenia.Text.Length == 0)
        {
            DisplayAlert("Error", "Ingrese usuario y contraseña", "Intentar nuevamente");
            return;
        }

        // Obtener los valores ingresados por el usuario
        string usuarioIngresado = txtUsuario.Text.Trim();
        string contrasenaIngresada = txtContrasenia.Text.Trim();

        bool accesoConcedido = false;

        
        for (int i = 0; i < usuarios.GetLength(0); i++)
        {
            if (usuarioIngresado == usuarios[i, 0] && contrasenaIngresada == usuarios[i, 1])
            {
                accesoConcedido = true;
                break;
            }
        }


        if (accesoConcedido)
        {
            Navigation.PushAsync(new Registro(usuarioIngresado));
        }
        else
        {
            DisplayAlert("Error", "Usuario o contraseña incorrectos", "Intentar nuevamente");
        }

    }
}