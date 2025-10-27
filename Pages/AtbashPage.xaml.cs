using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Coder.Pages
{
    /// <summary>
    /// Логика взаимодействия для AtbashPage.xaml
    /// </summary>
    public partial class AtbashPage : Page
    {
        public AtbashPage()
        {
            InitializeComponent();
        }

        // Алфавиты для русского и английского языков
        private const string RussianAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const string EnglishAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inputText = InputTextBox.Text;

                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Введите текст!");
                    return;
                }

                string alphabet = GetSelectedAlphabet();
                string result = AtbashCipher(inputText, alphabet);
                OutputTextBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private string AtbashCipher(string text, string alphabet)
        {
            string result = "";
            bool isRussian = alphabet == RussianAlphabet;

            foreach (char symbol in text)
            {
                char upperSymbol = char.ToUpper(symbol);

                if (alphabet.Contains(upperSymbol))
                {
                    // Находим индекс символа в алфавите
                    int index = alphabet.IndexOf(upperSymbol);
                    // Вычисляем зеркальный индекс (с конца алфавита)
                    int mirrorIndex = alphabet.Length - 1 - index;
                    char mirroredChar = alphabet[mirrorIndex];

                    // Сохраняем оригинальный регистр
                    result += char.IsLower(symbol) ? char.ToLower(mirroredChar) : mirroredChar;
                }
                else
                {
                    // Не-буквенные символы добавляем без изменений
                    result += symbol;
                }
            }

            return result;
        }

        private string GetSelectedAlphabet()
        {
            return RuLangRadio.IsChecked == true ? RussianAlphabet : EnglishAlphabet;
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
