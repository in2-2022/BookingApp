using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Presentation.Controls
{
    public partial class VirtualKeyboardControl : UserControl
    {
        public VirtualKeyboardControl()
        {
            InitializeComponent();
        }

        // Fokusirani TextBox
        public TextBox TargetTextBox { get; set; }

        private void Key_Click(object sender, RoutedEventArgs e)
        {
            if (TargetTextBox == null) return;
            if (sender is Button btn)
            {
                TargetTextBox.Text += btn.Content.ToString();
                TargetTextBox.CaretIndex = TargetTextBox.Text.Length;
            }
        }

        private void Space_Click(object sender, RoutedEventArgs e)
        {
            if (TargetTextBox == null) return;
            TargetTextBox.Text += " ";
            TargetTextBox.CaretIndex = TargetTextBox.Text.Length;
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (TargetTextBox == null) return;
            if (TargetTextBox.Text.Length > 0)
            {
                TargetTextBox.Text = TargetTextBox.Text.Substring(0, TargetTextBox.Text.Length - 1);
                TargetTextBox.CaretIndex = TargetTextBox.Text.Length;
            }
        }
    }
}