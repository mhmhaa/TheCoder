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
using Coder.Pages;

namespace Coder
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Инициализация - показываем стартовую панель, скрываем frame
            MainFrame.Visibility = Visibility.Collapsed;
            StartPanel.Visibility = Visibility.Visible;

            // Обработка горячей клавиши F1
            this.PreviewKeyDown += MainWindow_PreviewKeyDown;
        }

        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                ShowHelp();
                e.Handled = true;
            }
        }
        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            ShowHelp();
        }

        private void CaesarButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new CaesarPage());
        }
        private void VigenereButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new VigenerePage());
        }
        private void AtbashButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new AtbashPage());
        }
        private void CardanoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToPage(new ScytalePage());
        }
        private void NavigateToPage(Page page)
        {
            MainFrame.Navigate(page);
            StartPanel.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
        }
        public void NavigateToMain()
        {
            MainFrame.Visibility = Visibility.Collapsed;
            StartPanel.Visibility = Visibility.Visible;
            MainFrame.Navigate(null); // Очищаем историю навигации
        }
        private void ShowPage(Page page)
        {
            MainFrame.Navigate(page);
            StartPanel.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
        }

        public void ShowMainPage()
        {
            MainFrame.Visibility = Visibility.Collapsed;
            StartPanel.Visibility = Visibility.Visible;
            MainFrame.Content = null;
        }

        // Метод для открытия справки
        public void ShowHelp()
        {
            HelpWindow helpWindow = new HelpWindow();
            helpWindow.Owner = this;
            helpWindow.ShowDialog();
        }
    }
}
