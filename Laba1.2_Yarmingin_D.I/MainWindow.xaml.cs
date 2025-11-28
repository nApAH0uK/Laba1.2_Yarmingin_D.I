using System.Windows;
using System.Text;
using System.Globalization;

namespace Laba1._2_Yarmingin_D.I
{
    public partial class MainWindow : Window
    {
        private bool isDarkTheme = false;

        public MainWindow()
        {
            InitializeComponent();
            OutputText.Text = "Выберите транспорт и введите параметры, затем нажмите соответствующую кнопку";

            ExtraParamsPanel.Visibility = Visibility.Collapsed;
        }

        private void SwitchToLightTheme()
        {
            var uri = new Uri(@"Style/Light.xaml", UriKind.Relative);
            ResourceDictionary resourceDict = Application.LoadComponent(uri) as ResourceDictionary;
            Application.Current.Resources.Clear();
            Application.Current.Resources.MergedDictionaries.Add(resourceDict);
        }

        private void SwitchToDarkTheme()
        {
            var uri = new Uri(@"Style/Dark.xaml", UriKind.Relative);
            ResourceDictionary resourceDict = Application.LoadComponent(uri) as ResourceDictionary;
            Application.Current.Resources.Clear();
            Application.Current.Resources.MergedDictionaries.Add(resourceDict);
        }
        private void Theme_Click(object sender, RoutedEventArgs e)
        {
            if (isDarkTheme)
            {
                SwitchToLightTheme();
            }
            else
            {
                SwitchToDarkTheme();
            }

            isDarkTheme = !isDarkTheme;
        }


        private void Bicycle_Click(object sender, RoutedEventArgs e)
        {
            ExtraParamsPanel.Visibility = Visibility.Collapsed;

            if (ValidateBasicInput())
            {
                var bike = new Bicycle(GetSpeed(), GetName(), GetPassengers());
                var sb = new StringBuilder();

                sb.AppendLine("ВЕЛОСИПЕД");
                sb.AppendLine(bike.Info); 
                sb.AppendLine($"Время на 100 км: {bike.GetTime(100):F1} часов");
                sb.AppendLine($"Время на 100 км (ветер 10 км/ч): {bike.GetTime(100, 10):F1} часов");

                OutputText.Text = sb.ToString();
            }
        }

        private void Car_Click(object sender, RoutedEventArgs e)
        {
            ExtraParamsPanel.Visibility = Visibility.Visible;
            ExtraLabel1.Content = "Расход:";
            ExtraLabel2.Visibility = Visibility.Collapsed;
            ExtraTextBox2.Visibility = Visibility.Collapsed;

            if (ValidateBasicInput() && ValidateFuelRate())
            {
                var car = new Car(GetSpeed(), GetName(), GetPassengers(), GetFuelRate());
                var sb = new StringBuilder();

                sb.AppendLine("АВТОМОБИЛЬ");
                sb.AppendLine(car.Info); 
                sb.AppendLine($"Время на 100 км: {car.GetTime(100):F1} часов");


                OutputText.Text = sb.ToString();
            }
        }

        private void Truck_Click(object sender, RoutedEventArgs e)
        {
            ExtraParamsPanel.Visibility = Visibility.Visible;
            ExtraLabel1.Content = "Расход:";
            ExtraLabel2.Content = "Груз:";
            ExtraLabel2.Visibility = Visibility.Visible;
            ExtraTextBox2.Visibility = Visibility.Visible;

            if (ValidateBasicInput() && ValidateFuelRate() && ValidateCargo())
            {
                var truck = new Truck(GetSpeed(), GetName(), GetPassengers(), GetFuelRate(), GetCargo());
                var sb = new StringBuilder();

                sb.AppendLine("ГРУЗОВИК");
                sb.AppendLine(truck.Info); 
                sb.AppendLine($"Время на 100 км: {truck.GetTime(100):F1} часов");

                OutputText.Text = sb.ToString();
            }
        }

        private string GetName() => NameTextBox.Text;

        private double GetSpeed()
        {
            return ParseDouble(SpeedTextBox.Text);
        }

        private int GetPassengers()
        {
            int.TryParse(PassengersTextBox.Text, out int passengers);
            return passengers;
        }

        private double GetFuelRate()
        {
            return ParseDouble(ExtraTextBox1.Text);
        }

        private double GetCargo()
        {
            return ParseDouble(ExtraTextBox2.Text);
        }

        private double ParseDouble(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            string normalizedText = text.Replace(',', '.');

            if (double.TryParse(normalizedText, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            return 0;
        }

        private bool ValidateBasicInput()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название транспорта!", "Ошибка ввода");
                return false;
            }

            double speed = ParseDouble(SpeedTextBox.Text);
            if (speed <= 0)
            {
                MessageBox.Show("Введите корректную скорость (положительное число)!", "Ошибка ввода");
                return false;
            }

            if (!int.TryParse(PassengersTextBox.Text, out int passengers) || passengers < 0)
            {
                MessageBox.Show("Введите корректное количество пассажиров (неотрицательное число)!", "Ошибка ввода");
                return false;
            }

            return true;
        }

        private bool ValidateFuelRate()
        {
            double fuelRate = ParseDouble(ExtraTextBox1.Text);
            if (fuelRate < 0)
            {
                MessageBox.Show("Введите корректный расход топлива (неотрицательное число)!", "Ошибка ввода");
                return false;
            }
            return true;
        }

        private bool ValidateCargo()
        {
            double cargo = ParseDouble(ExtraTextBox2.Text);
            if (cargo < 0)
            {
                MessageBox.Show("Введите корректную массу груза (неотрицательное число)!", "Ошибка ввода");
                return false;
            }
            return true;
        }
    }
}