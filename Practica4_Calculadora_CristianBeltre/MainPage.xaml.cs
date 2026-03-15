namespace Practica4_Calculadora_CristianBeltre
{
    public partial class MainPage : ContentPage
    {
        private double primerNumero = 0;
        private double segundoNumero = 0;
        private string operadorActual = "";
        private bool operacionPendiente = false;
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnNumberClicked(object? sender, EventArgs e)
        {
            {
                Button button = (Button)sender;
                string numeroPresionado = button.Text;

                // Si el display muestra "0" o acabamos de hacer una operación
                if (lblDisplay.Text == "0" || lblDisplay.Text == "Error")
                {
                    lblDisplay.Text = numeroPresionado;
                    operacionPendiente = false;
                }
                else
                {
                    // Agregar el dígito al display
                    lblDisplay.Text += numeroPresionado;
                }
            }
        }

        private void OnOperatorClicked(object? sender, EventArgs e)
        {

            Button button = (Button)sender;
            string operadorPresionado = button.Text;

            if (!lblDisplay.Text.EndsWith(" "))
            {
                lblDisplay.Text += $" {operadorPresionado} ";
            }
        }
    
        private void OnEqualsClicked(object? sender, EventArgs e)
        {

            string[] elementos = lblDisplay.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (elementos.Length == 3)
            {
                double resultado = 0; // Moved declaration here so it's in scope for both switch and after

                if (double.TryParse(elementos[0], out primerNumero) &&
                    double.TryParse(elementos[2], out segundoNumero))
                {
                    operadorActual = elementos[1];

                    switch (operadorActual)
                    {
                        case "+": resultado = primerNumero + segundoNumero; break;
                        case "-": resultado = primerNumero - segundoNumero; break;
                        case "×": resultado = primerNumero * segundoNumero; break;
                        case "÷":
                            if (segundoNumero != 0)
                                resultado = primerNumero / segundoNumero;
                            else
                            {
                                lblDisplay.Text = "Error";
                                return;
                            }
                            break;
                    }

                    // Mostrar el resultado final
                    lblDisplay.Text = resultado.ToString();
                }
                // Agregar al historial
                string operacion = $"{primerNumero} {operadorActual} {segundoNumero} ={resultado} ";
                lblHistorial.Text = operacion + "\n" + lblHistorial.Text;
                // Mantener solo las últimas 3 líneas
                var lineas = lblHistorial.Text.Split('\n');
                if (lineas.Length > 3)
                {
                    lblHistorial.Text = string.Join("\n", lineas.Take(3));
                }

            }
        }


        private void OnClearClicked(object? sender, EventArgs e)
        {
            lblDisplay.Text = "0";
            primerNumero = 0;
            segundoNumero = 0;
            operadorActual = "";
            operacionPendiente = false;
        }

    }
}
