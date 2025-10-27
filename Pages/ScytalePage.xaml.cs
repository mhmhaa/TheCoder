using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace Coder.Pages
{
    public partial class ScytalePage : Page
    {
        public ScytalePage()
        {
            InitializeComponent();
        }

        // Класс для визуализации ячейки таблицы
        public class TableCell
        {
            public string Symbol { get; set; }
            public string BackgroundColor { get; set; }
            public string TextColor { get; set; }
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inputText = InputTextBox.Text;
                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Введите текст для шифрования!");
                    return;
                }

                int diameter = int.Parse(DiameterTextBox.Text);
                char filler = string.IsNullOrEmpty(FillerTextBox.Text) ? '-' : FillerTextBox.Text[0];

                if (diameter <= 0)
                {
                    MessageBox.Show("Диаметр должен быть положительным числом!");
                    return;
                }

                string result = EncryptSparta(inputText, diameter, filler);
                OutputTextBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при шифровании: {ex.Message}");
            }
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inputText = InputTextBox.Text;
                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Введите текст для дешифрования!");
                    return;
                }

                int diameter = int.Parse(DiameterTextBox.Text);
                char filler = string.IsNullOrEmpty(FillerTextBox.Text) ? '-' : FillerTextBox.Text[0];

                if (diameter <= 0)
                {
                    MessageBox.Show("Диаметр должен быть положительным числом!");
                    return;
                }

                string result = DecryptSparta(inputText, diameter, filler);
                OutputTextBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при дешифровании: {ex.Message}");
            }
        }

        private string EncryptSparta(string text, int diameter, char filler)
        {
            // Вычисляем количество строк
            int rows = CalculateRows(text.Length, diameter);

            // Создаем таблицу
            char[,] table = new char[rows, diameter];
            int textIndex = 0;

            // Заполняем таблицу построчно (как на палке)
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < diameter; col++)
                {
                    if (textIndex < text.Length)
                    {
                        table[row, col] = text[textIndex++];
                    }
                    else
                    {
                        table[row, col] = filler;
                    }
                }
            }

            // Считываем по столбцам (как при разматывании)
            string result = "";
            for (int col = 0; col < diameter; col++)
            {
                for (int row = 0; row < rows; row++)
                {
                    result += table[row, col];
                }
            }

            ShowTableVisualization(table, diameter, rows, true);
            return result;
        }

        private string DecryptSparta(string text, int diameter, char filler)
        {
            // Вычисляем количество строк
            int rows = CalculateRows(text.Length, diameter);

            // Создаем таблицу
            char[,] table = new char[rows, diameter];
            int textIndex = 0;

            // Заполняем таблицу по столбцам (как при шифровании)
            for (int col = 0; col < diameter; col++)
            {
                for (int row = 0; row < rows; row++)
                {
                    if (textIndex < text.Length)
                    {
                        table[row, col] = text[textIndex++];
                    }
                    else
                    {
                        table[row, col] = filler;
                    }
                }
            }

            // Считываем построчно (восстанавливаем исходный текст)
            string result = "";
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < diameter; col++)
                {
                    if (table[row, col] != filler)
                    {
                        result += table[row, col];
                    }
                }
            }

            ShowTableVisualization(table, diameter, rows, false);
            return result;
        }

        private int CalculateRows(int textLength, int diameter)
        {
            // Вычисляем необходимое количество строк
            return (textLength + diameter - 1) / diameter;
        }

        private void ShowTableVisualization(char[,] table, int diameter, int rows, bool isEncryption)
        {
            var cells = new List<TableCell>();

            // Отображаем таблицу построчно
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < diameter; col++)
                {
                    cells.Add(new TableCell
                    {
                        Symbol = table[row, col].ToString(),
                        BackgroundColor = isEncryption ? "#E0FFE0" : "#FFE0E0",
                        TextColor = "Black"
                    });
                }
            }

            // Устанавливаем количество колонок для UniformGrid
            TableVisualization.SetValue(UniformGrid.ColumnsProperty, diameter);
            TableVisualization.ItemsSource = cells;
        }

        private void ShowTableButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inputText = InputTextBox.Text;
                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Введите текст!");
                    return;
                }

                int diameter = int.Parse(DiameterTextBox.Text);
                char filler = string.IsNullOrEmpty(FillerTextBox.Text) ? '-' : FillerTextBox.Text[0];

                if (diameter <= 0)
                {
                    MessageBox.Show("Диаметр должен быть положительным числом!");
                    return;
                }

                // Показываем таблицу заполнения
                int rows = CalculateRows(inputText.Length, diameter);
                char[,] table = new char[rows, diameter];
                int textIndex = 0;

                // Заполняем таблицу построчно
                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < diameter; col++)
                    {
                        table[row, col] = textIndex < inputText.Length ? inputText[textIndex++] : filler;
                    }
                }

                ShowTableVisualization(table, diameter, rows, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }


        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(OutputTextBox.Text))
            {
                Clipboard.SetText(OutputTextBox.Text);
                MessageBox.Show("Текст скопирован в буфер обмена!", "Успех",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Нет текста для копирования!", "Внимание",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = "";
            OutputTextBox.Text = "";
            TableVisualization.ItemsSource = null;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем ссылку на главное окно и вызываем метод возврата
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToMain();
            }
        }
        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.ShowHelp();
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                if (Application.Current.MainWindow is MainWindow mainWindow)
                {
                    mainWindow.ShowHelp();
                    e.Handled = true;
                }
            }
            base.OnPreviewKeyDown(e);
        }
    }
}