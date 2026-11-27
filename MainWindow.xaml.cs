using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Web.WebView2.Wpf;
using System.Windows.Media;

namespace UltraBrowserWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AddNewTab();
        }
        
        private WebView2? GetCurrentBrowser()
        {
            var tab = TabControl.SelectedItem as TabItem;
            return tab?.Content as WebView2;
        }

        private void CreateNewTab(string url = "https://www.google.com")
        {
            var browser = new WebView2();

            var tab = new TabItem();

            // Başlık paneli
            var headerPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            var title = new TextBlock
            {
                Text = "Yeni Sekme",
                Margin = new Thickness(0, 0, 5, 0)
            };

            var closeButton = new Button
            {
                Content = "X",
                Width = 20,
                Height = 20,
                Padding = new Thickness(0),
            };

            closeButton.Click += (s, e) =>
            {
                TabControl.Items.Remove(tab);
            };

            headerPanel.Children.Add(title);
            headerPanel.Children.Add(closeButton);

            tab.Header = headerPanel;
            tab.Content = browser;

            TabControl.Items.Add(tab);
            TabControl.SelectedItem = tab;

            browser.Source = new Uri(url);
            
            browser.NavigationCompleted += (s, e) =>
            {
                title.Text = browser.CoreWebView2.DocumentTitle;

                // Adres çubuğunu güncelle
                UrlBox.Text = browser.Source.ToString();
            };
        }

        private void AddNewTab(string url = "https://www.google.com")
        {
            var browser = new WebView2();
            browser.Source = new Uri(url);

            var tab = new TabItem();

            // Header layout
            var headerPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            var title = new TextBlock
            {
                Text = "Yeni Sekme",
                Margin = new Thickness(0, 0, 5, 0)
            };

            var closeButton = new Button
            {
                Content = "X",
                Width = 20,
                Height = 20,
                Padding = new Thickness(0),
                Background = Brushes.Transparent
            };

            closeButton.Click += (s, e) =>
            {
                TabControl.Items.Remove(tab);
            };

            headerPanel.Children.Add(title);
            headerPanel.Children.Add(closeButton);

            tab.Header = headerPanel;
            tab.Content = browser;

            TabControl.Items.Add(tab);
            TabControl.SelectedItem = tab;

            browser.NavigationCompleted += (s, e) =>
            {
                title.Text = browser.CoreWebView2.DocumentTitle;
            };
        }

        private void NewTabBtn_Click(object? sender, RoutedEventArgs e)
        {
            AddNewTab();
        }

        private void UrlBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var browser = GetCurrentBrowser();

                if (browser != null)
                {
                    browser.Source = new System.Uri(UrlBox.Text);
                }
            }
        }

        private void BackBtn_Click(object? sender, RoutedEventArgs e)
        {
            var browser = GetCurrentBrowser();
            if (browser?.CanGoBack == true)
                browser.GoBack();
        }

        private void ForwardBtn_Click(object? sender, RoutedEventArgs e)
        {
            var browser = GetCurrentBrowser();
            if (browser?.CanGoForward == true)
                browser.GoForward();
        }

        private void RefreshBtn_Click(object? sender, RoutedEventArgs e)
        {
            GetCurrentBrowser()?.Reload();
        }
    }
}