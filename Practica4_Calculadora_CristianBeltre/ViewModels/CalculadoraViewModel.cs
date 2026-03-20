using Microsoft.Maui.Graphics.Text;
using Practica4_Calculadora_CristianBeltre.Helpers;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Practica4_Calculadora_CristianBeltre.ViewModels
{
    public class CalculadoraViewModel : INotifyPropertyChanged
    {
        // Propiedades privadas (el estado de la calculadora)
        private double primerNumero = 0;
        private double segundoNumero = 0;
        private string operadorActual = "";
        private bool operacionPendiente = false;
        // Propiedad Display con binding
        private string display = "0";
        private string operationDisplay = "";
        //Propiedad History
        private string history = "";

        public event PropertyChangedEventHandler? PropertyChanged;

        public string OperationDisplay
        {
            get => operationDisplay;
            set
            {
                operationDisplay = value;
                OnPropertyChanged();
            }
        }

        public string Display
        {
            get => display;
            set
            {
                display = value;
                OnPropertyChanged();
            }
        }

        public string Historial
        {
            get => history;
            set
            {
                history = value;
                OnPropertyChanged();
            }
        }
        // Commands
        public ICommand NumberCommand { get; set; }
        public ICommand OperatorCommand { get; set; }
        public ICommand EqualsCommand { get; set; }
        public ICommand ClearCommand { get; set; }
        public CalculadoraViewModel()
        {
            // Inicializar Commands
            NumberCommand = new RelayCommand<string>(OnNumber);
            OperatorCommand = new RelayCommand<string>(OnOperator);
            EqualsCommand = new RelayCommand(OnEquals);
            ClearCommand = new RelayCommand(OnClear);
        }

        private void OnNumber(string numero)
        {
            if (Display == "0" || Display == "Error" || operacionPendiente)
            {
                Display = numero;
                operacionPendiente = false;
            }
            else
            {
                Display += numero;
            }
        }

        private void OnOperator(string operador)
        {
            if (double.TryParse(Display, out double num))
            {
                primerNumero = num;
            }
            operadorActual = operador;
            OperationDisplay = $"{primerNumero} {operadorActual}";
            operacionPendiente = true;
        }
       

        private void OnEquals()
        {
            segundoNumero = double.Parse(Display);
            double resultado = 0;
            switch (operadorActual)
            {
                case "+":
                    resultado = primerNumero + segundoNumero;
                    break;
                case "-":
                    resultado = primerNumero - segundoNumero;
                    break;
                case "×":
                    resultado = primerNumero * segundoNumero;
                    break;
                case "÷":
                    if (segundoNumero != 0)
                        resultado = primerNumero / segundoNumero;
                    else
                    {
                        Display = "Error";
                        return;
                    }
                    break;
            }
            OperationDisplay = $"{primerNumero} {operadorActual} {segundoNumero} =";
            Display = resultado.ToString();
            operacionPendiente = true;

            string operacion = $"{primerNumero} {operadorActual} {segundoNumero} = {resultado}";
            Historial = operacion + "\n" + history.ToString();
        }
        private void OnClear()
        {
            Display = "0";
            OperationDisplay = "";
            primerNumero = 0;
            segundoNumero = 0;
            operadorActual = "";
            operacionPendiente = false;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
