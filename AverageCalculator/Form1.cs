using System;
using System.Linq;
using System.Windows.Forms;

namespace AverageCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string input = txtNumbers.Text.Trim();

            // Проверка на пустое поле
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Поле ввода не заполнено! Введите числа от 1 до 5 через запятую или пробел.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblResult.Text = "Результат: ---";
                return;
            }

            // Разделяем числа по запятой или пробелу
            string[] parts = input.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            double[] numbers = new double[parts.Length];
            bool hasError = false;
            string errorMessage = "";

            // Парсим числа и проверяем диапазон
            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i].Replace('.', ','), out double number))
                {
                    hasError = true;
                    errorMessage = $"Некорректные данные! '{parts[i]}' не является числом.";
                    break;
                }

                // Проверка на диапазон от 1 до 5
                if (number < 1 || number > 5)
                {
                    hasError = true;
                    errorMessage = $"Ошибка! Число {number} не входит в диапазон от 1 до 5.";
                    break;
                }

                numbers[i] = number;
            }

            // Если ошибка при парсинге или диапазоне
            if (hasError)
            {
                MessageBox.Show(errorMessage + "\n\nДопустимые значения: числа от 1 до 5.\n" +
                    "Пример: 5, 4, 5, 3 или 5 4 5 3",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblResult.Text = "Результат: ---";
                return;
            }

            // Вычисляем среднее арифметическое
            double average = numbers.Average();

            // Выводим результат с округлением до 2 знаков
            lblResult.Text = $"Результат: {average:F2}";

            // Дополнительная информация о введенных числах
            lblCountInfo.Text = $"Введено чисел: {numbers.Length} | Сумма: {numbers.Sum():F2}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNumbers.Clear();
            lblResult.Text = "Результат: ---";
            lblCountInfo.Text = "";
            txtNumbers.Focus();
        }
    }
}