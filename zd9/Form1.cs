using System;
using System.Windows.Forms;

namespace zd9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            // проверяем, ввел ли пользователь число
            if (double.TryParse(txtInput.Text, out double inputTemp))
            {
                double result = 0;

                //  проверяем, какой RadioButton выбран
                if (rbCelsius.Checked)
                {
                    // если выбран rbCelsius, значит мы переводим из цельсия в фаренгейт
                    result = CelsiusToFahrenheit(inputTemp);
                    lblResult.Text = $"{inputTemp} °C = {result:F2} °F";
                }
                else if (rbFahrenheit.Checked)
                {
                    // если выбран rbFahrenheit, значит мы переводим из фаренгейта в цельсий
                    result = FahrenheitToCelsius(inputTemp);
                    lblResult.Text = $"{inputTemp} °F = {result:F2} °C";
                }
            }
            else
            {
                // если пользователь ввел буквы вместо цифр
                MessageBox.Show("Пожалуйста, введите корректное число!", "Ошибка");
            }
        }

        // метод для конвертации из Цельсия в Фаренгейт
        // Формула: (C * 9/5) + 32
        private double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        // метод для конвертации из Фаренгейта в Цельсий
        // Формула: (F - 32) * 5/9
        private double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
    }
}