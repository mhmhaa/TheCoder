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
    public partial class CaesarPage : Page
    {
        public CaesarPage()
        {
            InitializeComponent();
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            // Реализация шифрования Цезаря
            string input = InputTextBox.Text;
            if (int.TryParse(ShiftTextBox.Text, out int shift))
            {
                string result = CaesarEncrypt(input, shift);
                OutputTextBox.Text = result;
            }
        }
        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            // Реализация дешифрования Цезаря
            string input = InputTextBox.Text;
            if (int.TryParse(ShiftTextBox.Text, out int shift))
            {
                string result = CaesarDecrypt(input, shift);
                OutputTextBox.Text = result;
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
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем ссылку на главное окно и вызываем метод возврата
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToMain();
            }
        }

        private string CaesarEncrypt(string text, int shift)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char character = text[i];

                if (RuLangRB.IsChecked == true)
                {
                    // Русский алфавит
                    if (character >= 'А' && character <= 'Я')
                    {
                        result[i] = (char)('А' + (character - 'А' + shift) % 32);
                    }
                    else if (character >= 'а' && character <= 'я')
                    {
                        result[i] = (char)('а' + (character - 'а' + shift) % 32);
                    }
                    else
                    {
                        result[i] = character;
                    }
                }
                else
                {
                    // Английский алфавит
                    if (character >= 'A' && character <= 'Z')
                    {
                        result[i] = (char)('A' + (character - 'A' + shift) % 26);
                    }
                    else if (character >= 'a' && character <= 'z')
                    {
                        result[i] = (char)('a' + (character - 'a' + shift) % 26);
                    }
                    else
                    {
                        result[i] = character;
                    }
                }
            }
            return new string(result);
        }

        private string CaesarDecrypt(string text, int shift)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            char[] result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char character = text[i];

                if (RuLangRB.IsChecked == true)
                {
                    // Русский алфавит
                    if (character >= 'А' && character <= 'Я')
                    {
                        result[i] = (char)('А' + (character - 'А' - shift + 32) % 32);
                    }
                    else if (character >= 'а' && character <= 'я')
                    {
                        result[i] = (char)('а' + (character - 'а' - shift + 32) % 32);
                    }
                    else
                    {
                        result[i] = character;
                    }
                }
                else
                {
                    // Английский алфавит
                    if (character >= 'A' && character <= 'Z')
                    {
                        result[i] = (char)('A' + (character - 'A' - shift + 26) % 26);
                    }
                    else if (character >= 'a' && character <= 'z')
                    {
                        result[i] = (char)('a' + (character - 'a' - shift + 26) % 26);
                    }
                    else
                    {
                        result[i] = character;
                    }
                }
            }

            return new string(result);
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
