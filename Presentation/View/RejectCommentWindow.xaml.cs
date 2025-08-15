using System.Windows;

namespace BookingApp.Presentation.View
{
    public partial class RejectCommentWindow : Window
    {
        public string Comment { get; private set; }
        public bool LeaveComment { get; private set; }

        public RejectCommentWindow()
        {
            InitializeComponent();
        }

        private void NoComment_Click(object sender, RoutedEventArgs e)
        {
            LeaveComment = false;
            Comment = null;
            DialogResult = true;
            Close();
        }

        private void SubmitComment_Click(object sender, RoutedEventArgs e)
        {
            var text = CommentBox.Text?.Trim();
            LeaveComment = true;
            Comment = string.IsNullOrWhiteSpace(text) ? null : text; // samo ako nije prazan
            DialogResult = true;
            Close();
        }
    }
}