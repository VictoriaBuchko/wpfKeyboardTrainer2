using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace KeyboardTrainer2
{
    public partial class MainWindow : Window
    {
        private string currentText = string.Empty;
        private int correctInputCount = 0;
        private int mistakeCount = 0;
        private Stopwatch stopwatch = new();
        private Dictionary<Button, Brush> originalColors = new();

        public MainWindow()
        {
            InitializeComponent();
            UpdateControls(false);
            this.PreviewKeyDown += MainWindow_PreviewKeyDown;
            this.PreviewKeyUp += MainWindow_PreviewKeyUp;

            foreach (var btn in GetAllKeys())
                originalColors[btn] = btn.Background;
        }

        //відображення значення складності при зміні повзунка
        private void DifficultySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (DifficultyValueText != null)
                DifficultyValueText.Text = ((int)DifficultySlider.Value).ToString();
        }

        //генерує текст і скидає лічильники
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            correctInputCount = 0;
            mistakeCount = 0;
            currentText = GenerateRandomString((int)DifficultySlider.Value, CaseSensitiveCheckBox.IsChecked == true);
            TrainingTextBlock.Text = currentText;
            stopwatch.Restart();
            UpdateControls(true);
            UpdateStatistics();
        }

        //зупиняє гру і скидає всі дані
        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            stopwatch.Stop();
            TrainingTextBlock.Text = string.Empty;
            currentText = string.Empty;
            correctInputCount = 0;
            mistakeCount = 0;
            UpdateControls(false);
            SpeedTextBlock.Text = "0";
            FailsTextBlock.Text = "0";
        }

        //обробляє натискання клавіші(підсвічує і перевіряє правильність введення)
        private void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var keyButton = FindButtonByKey(e.Key);
            if (keyButton != null)
                keyButton.Background = Brushes.Yellow;

            if (!string.IsNullOrEmpty(currentText) && correctInputCount < currentText.Length)
            {
                string keyStr = keyButton?.Content.ToString() ?? string.Empty;
                char expectedChar = currentText[correctInputCount];

                if (keyStr.Length == 1 && keyStr.Equals(expectedChar.ToString(),
                    StringComparison.InvariantCultureIgnoreCase))
                {
                    correctInputCount++;
                    UpdateTrainingText();
                }
                else if (keyStr.Length == 1)
                {
                    mistakeCount++;
                }

                UpdateStatistics();
            }

            e.Handled = e.Key == Key.Space || e.Key == Key.Tab;
        }

        //оригінальний колір клавіші після натискання
        private void MainWindow_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            var keyButton = FindButtonByKey(e.Key);
            if (keyButton != null && originalColors.TryGetValue(keyButton, out var original))
                keyButton.Background = original;
        }

        //оновлює текст гри або завершує сесію якщо весь текст введено
        private void UpdateTrainingText()
        {
            if (correctInputCount >= currentText.Length)
            {
                stopwatch.Stop();
                int speed = stopwatch.Elapsed.TotalMinutes > 0
                    ? (int)(correctInputCount / stopwatch.Elapsed.TotalMinutes)
                    : 0;

                MessageBox.Show(
                    $"\nШвидкість: {speed} симв/хв\nПомилок: {mistakeCount}",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                StopButton_Click(null, null);
                return;
            }

            TrainingTextBlock.Text = currentText.Substring(correctInputCount);
        }

        //оновлює лічильник і швидкість введення
        private void UpdateStatistics()
        {
            FailsTextBlock.Text = mistakeCount.ToString();

            if (stopwatch.Elapsed.TotalMinutes > 0 && correctInputCount > 0)
            {
                int speed = (int)(correctInputCount / stopwatch.Elapsed.TotalMinutes);
                SpeedTextBlock.Text = speed.ToString();
            }
        }

        //вмикає або вимикає елементи керування залежно від стану гри
        private void UpdateControls(bool isTraining)
        {
            StartButton.IsEnabled = !isTraining;
            StopButton.IsEnabled = isTraining;
            DifficultySlider.IsEnabled = !isTraining;
            CaseSensitiveCheckBox.IsEnabled = !isTraining;
        }

        //генерує випадковий рядок
        private string GenerateRandomString(int length, bool caseSensitive)
        {
            const string lower = "qwertyuiopasdfghjklzxcvbnm";
            const string upper = "QWERTYUIOPASDFGHJKLZXCVBNM";
            const string numbers = "1234567890";

            string chars = lower + numbers;
            if (caseSensitive) chars += upper;

            var random = new Random();
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
                sb.Append(chars[random.Next(chars.Length)]);
            return sb.ToString();
        }

        private Button? FindButtonByKey(Key key)
        {
            string keyStr = key switch
            {
                Key.Space => "Space",
                Key.OemComma => ",",
                Key.OemPeriod => ".",
                Key.OemMinus => "-",
                Key.OemPlus => "=",
                Key.OemQuestion => "/",
                Key.OemSemicolon => ";",
                Key.OemQuotes => "'",
                Key.OemOpenBrackets => "[",
                Key.OemCloseBrackets => "]",
                Key.OemBackslash or Key.OemPipe => "\\",
                Key.OemTilde => "`",
                Key.D0 => "0",
                Key.D1 => "1",
                Key.D2 => "2",
                Key.D3 => "3",
                Key.D4 => "4",
                Key.D5 => "5",
                Key.D6 => "6",
                Key.D7 => "7",
                Key.D8 => "8",
                Key.D9 => "9",
                _ => key.ToString()
            };

            return GetAllKeys().FirstOrDefault(b =>
                b.Content.ToString()!.Equals(keyStr, StringComparison.InvariantCultureIgnoreCase));
        }
        private IEnumerable<Button> GetAllKeys()
        {
            return KeyboardPanel.Children
                .OfType<StackPanel>()
                .SelectMany(sp => sp.Children.OfType<Button>());
        }
    }
}