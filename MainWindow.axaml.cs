using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;

namespace LR1_AvaloniaProject
{
    public partial class MainWindow : Window
    {
        // Random generator for the style changes
        private readonly Random _random = new Random();

        // Arrays for random selection
        private readonly IBrush[] _backgrounds = { Brushes.AliceBlue, Brushes.DarkSlateBlue, Brushes.Gray, Brushes.SeaGreen, Brushes.IndianRed, Brushes.Indigo };
        private readonly IBrush[] _foregrounds = { Brushes.Black, Brushes.White, Brushes.Yellow, Brushes.Cyan };
        private readonly string[] _fonts = { "Monospace", "Arial", "Courier New", "Verdana", "Times New Roman" };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonCopy_Click(object sender, RoutedEventArgs e)
        {
            TextBox2.Text = TextBox1.Text;
        }

        private void ToggleVisibility(object sender, RoutedEventArgs e)
        {
            if (TextBox1 == null || TextBox2 == null) return;
            bool isVisible = (CheckVisible?.IsChecked == true);
            TextBox1.IsVisible = isVisible;
            TextBox2.IsVisible = isVisible;
        }

        private void ToggleEnabled(object sender, RoutedEventArgs e)
        {
            if (TextBox1 == null || TextBox2 == null) return;
            bool isEnabled = (CheckEnabled?.IsChecked == true);
            TextBox1.IsEnabled = isEnabled;
            TextBox2.IsEnabled = isEnabled;
        }

        private void ButtonAddToList_Click(object sender, RoutedEventArgs e)
        {
            if (ComboBox1.SelectedItem is ComboBoxItem item)
            {
                string? content = item.Content?.ToString();
                if (!string.IsNullOrEmpty(content))
                {
                    ListBox1.Items.Add(content);
                }
            }
        }

        private void ButtonClear_Click(object sender, RoutedEventArgs e) => ListBox1.Items.Clear();

        private void ListBox_DoubleTapped(object sender, RoutedEventArgs e)
        {
            if (sender is ListBox lb && lb.SelectedItem != null)
            {
                lb.Items.Remove(lb.SelectedItem);
            }
        }

        private void ButtonChangeStyle_Click(object sender, RoutedEventArgs e)
        {
            // Pick random values
            var randomBg = _backgrounds[_random.Next(_backgrounds.Length)];
            var randomFg = _foregrounds[_random.Next(_foregrounds.Length)];
            var randomFont = _fonts[_random.Next(_fonts.Length)];
            double randomSize = _random.Next(12, 24);

            // Apply to Window
            this.Background = randomBg;
            this.Foreground = randomFg;
            this.FontFamily = new FontFamily(randomFont);
            this.FontSize = randomSize;

            this.Title = $"Style: {randomFont} at {randomSize}px";
        }

        private void ButtonExit_Click(object sender, RoutedEventArgs e) => Close();
    }
}