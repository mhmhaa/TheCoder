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
    /// Логика взаимодействия для VigenerePage.xaml
    /// </summary>
    public partial class VigenerePage : Page
    {
        public VigenerePage()
        {
            InitializeComponent();
        }

        private const string RussianAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const string EnglishAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inputText = InputTextBox.Text.ToUpper();
                string key = KeyTextBox.Text.ToUpper();

                if (string.IsNullOrEmpty(inputText) || string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Введите текст и ключ!");
                    return;
                }

                string alphabet = GetSelectedAlphabet();
                string result = VigenereCipher(inputText, key, alphabet, true);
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
                string inputText = InputTextBox.Text.ToUpper();
                string key = KeyTextBox.Text.ToUpper();

                if (string.IsNullOrEmpty(inputText) || string.IsNullOrEmpty(key))
                {
                    MessageBox.Show("Введите текст и ключ!");
                    return;
                }

                string alphabet = GetSelectedAlphabet();
                string result = VigenereCipher(inputText, key, alphabet, false);
                OutputTextBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при дешифровании: {ex.Message}");
            }
        }

        private string VigenereCipher(string text, string key, string alphabet, bool encrypt)
        {
            string result = "";
            int keyIndex = 0;
            int alphabetLength = alphabet.Length;

            // Подготавливаем ключ (удаляем не-буквенные символы)
            string cleanKey = "";
            foreach (char c in key)
            {
                if (alphabet.Contains(c))
                    cleanKey += c;
            }

            if (string.IsNullOrEmpty(cleanKey))
            {
                MessageBox.Show("Ключ должен содержать буквы выбранного алфавита!");
                return "";
            }

            foreach (char symbol in text)
            {
                if (alphabet.Contains(symbol))
                {
                    int textIndex = alphabet.IndexOf(symbol);
                    int keyCharIndex = alphabet.IndexOf(cleanKey[keyIndex % cleanKey.Length]);

                    int newIndex;
                    if (encrypt)
                    {
                        // Шифрование: (textIndex + keyIndex) mod alphabetLength
                        newIndex = (textIndex + keyCharIndex) % alphabetLength;
                    }
                    else
                    {
                        // Дешифрование: (textIndex - keyIndex + alphabetLength) mod alphabetLength
                        newIndex = (textIndex - keyCharIndex + alphabetLength) % alphabetLength;
                    }

                    result += alphabet[newIndex];
                    keyIndex++;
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
