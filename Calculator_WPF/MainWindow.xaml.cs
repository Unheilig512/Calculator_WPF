using Arithmetic_Calculation;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
namespace Calculator_WPF
{

    public partial class MainWindow : Window
    {
        BigInteger results;
        Queue decision = new Queue();

        public MainWindow()
        {
            InitializeComponent();
        }

        public void PrintResult(BigInteger result, char sign)
        {
            ResultTextBox.Text = result.ToString();
            decision.Enqueue(FirstNumberTextBox.Text + ' ' + sign + ' ' + SecondNumberTextBox.Text + " = " + result);           
            
        }
        public void PrintResult(double result, char sign)
        {
            ResultTextBox.Text = result.ToString();
            if (sign == '√')
            {
                decision.Enqueue(sign + FirstNumberTextBox.Text + " = " + result);
            }
            else
            {
                decision.Enqueue(FirstNumberTextBox.Text + sign + SecondNumberTextBox.Text + " = " + result);
            }
            
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            History historyWindow = new History();
            historyWindow.HistoryListBox.Items.Clear();
            if (decision.Count == 0)
            {
                MessageBox.Show("История пуста!",
                    "История",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }
            foreach (var item in decision)
            {
                historyWindow.HistoryListBox.Items.Add(item);
            }
            historyWindow.ShowDialog();
        }

        // Метод для получения чисел из текстовых полей
        public bool TryGetNumbers(out BigInteger first, out BigInteger second)
        {
            first = 0;
            second = 0;

            if (!BigInteger.TryParse(FirstNumberTextBox.Text, out first))
            {
                MessageBox.Show("Введите корректное первое число!",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                FirstNumberTextBox.Focus();
                return false;
            }

            if (!BigInteger.TryParse(SecondNumberTextBox.Text, out second))
            {
                MessageBox.Show("Введите корректное второе число!",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                SecondNumberTextBox.Focus();
                return false;
            }

            return true;
        }

        // Обработчик кнопки сложения
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out BigInteger first, out BigInteger second))
            {
                PrintResult(Using.Add(first, second), '-');
            }
        }

        // Обработчик кнопки вычитания
        private void SubtractButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out BigInteger first, out BigInteger second))
            {
                PrintResult(Using.Subtract(first, second), '-');
            }
        }

        // Обработчик кнопки умножения
        private void MultiplyButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out BigInteger first, out BigInteger second))
            {
                PrintResult(Using.Multiply(first, second), '*');
            }
        }
        //!
        // Обработчик кнопки деления
        private void DivideButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out BigInteger first, out BigInteger second))
            {
                if (second == 0) return;
                PrintResult(Using.Divide(first, second), '/');

            }
        }

        private void SqrtButton_Click(object sender, RoutedEventArgs e)
        {
            if (!BigInteger.TryParse(FirstNumberTextBox.Text, out BigInteger first))
            {
                MessageBox.Show("Введите корректное первое число!",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                FirstNumberTextBox.Focus();
                return;
            }
            if (first < 0)
            {
                MessageBox.Show("Невозможно извлечь квадратный корень из отрицательного числа!",
                    "Ошибка ввода",
                     MessageBoxButton.OK,
                     MessageBoxImage.Warning);
                FirstNumberTextBox.Focus();
                return;
            }
            PrintResult(Using.SQRT(first), '√');
        }

        private void PowerButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out BigInteger first, out BigInteger second))
            {
                PrintResult(Using.Power(first, second), '^');
            }
        }

        private void ProcentButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out BigInteger first, out BigInteger second))
            {
                PrintResult(Using.Procent(first, second), '%');
            }
        }


        private void M_plus_Click(object sender, RoutedEventArgs e)
        {
            if (ResultTextBox.Text != "") results += BigInteger.Parse(ResultTextBox.Text);
        }

        private void M_minus_Click(object sender, RoutedEventArgs e)
        {
            if (ResultTextBox.Text != "") results -= BigInteger.Parse(ResultTextBox.Text);
        }

        private void MC_Click(object sender, RoutedEventArgs e)
        {
            results = 0;
        }
        private void MR_Click(object sender, RoutedEventArgs e)
        {
            ResultTextBox.Text = results.ToString();
        }


        // Обработчик кнопки очистки
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            FirstNumberTextBox.Text = string.Empty;
            SecondNumberTextBox.Text = string.Empty;
            ResultTextBox.Text = string.Empty;
            FirstNumberTextBox.Focus();
        }


        private void Window_Closed(object sender, System.ComponentModel.CancelEventArgs e)
        {
            StreamWriter st = new StreamWriter("History.txt");
            foreach (var i in decision)
            {
                st.WriteLine(i);
            }
            st.Close();
        }
    }
}
