using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Navigation;
using BookingApp.Commands;
using BookingApp.Services;
using BookingApp.Model;
using BookingApp.Presentation.View;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using BookingApp.ViewModels;
using MessageBox = System.Windows.Forms.MessageBox;

namespace BookingApp.Presentation.ViewModel;

public class CreateForumPageViewModel:ViewModelBase
{
    private readonly ForumService _forumService;
    private readonly AccommodationService _accommodationService;
    private readonly User _loggedInUser;

    public ObservableCollection<string> Locations { get; set; }
    public string SelectedLocation { get; set; }
    public string _forumName { get; set; }
    public string ForumName
    {
        get => _forumName;
        set
        {
            _forumName = value;
            OnPropertyChanged(nameof(ForumName));
            OnPropertyChanged(nameof(IsForumNameTooLong));
            OnPropertyChanged(nameof(CanSubmit));
        }
    }
    public string _firstComment{get;set;}

    public string FirstComment
    {
        get => _firstComment;
        set
        {
            _firstComment = value;
            OnPropertyChanged(nameof(FirstComment));
            OnPropertyChanged(nameof(IsCommentTooLong));
            OnPropertyChanged(nameof(CanSubmit));
            CommandManager.InvalidateRequerySuggested();
        }
    }

// restrikcije
    public bool IsForumNameTooLong => !string.IsNullOrEmpty(ForumName) && ForumName.Length > 40;
    public bool IsCommentTooLong => !string.IsNullOrEmpty(FirstComment) && FirstComment.Length > 300;

    //korisceno za demo-da se prikaze da se moze submitovati
    private bool _forceEnableSubmit;

    // dugme dostupno samo ako je sve validno ili ako je demo
    public bool CanSubmit =>
        _forceEnableSubmit || (
            !string.IsNullOrWhiteSpace(ForumName) &&
            !string.IsNullOrWhiteSpace(FirstComment) &&
            !IsForumNameTooLong &&
            !IsCommentTooLong);

    public ICommand SubmitCommand { get; }

    public CreateForumPageViewModel(User user)
    {
        _forumService = new ForumService();
        _accommodationService = new AccommodationService();
        _loggedInUser = user;

        Locations = new ObservableCollection<string>(
            _accommodationService.GetAll()
                .Select(a => $"{a.City}, {a.Country}")
                .Distinct()
        );

        SubmitCommand = new RelayCommand(_ => CreateForum(), _ => CanSubmit);
    }

    private void CreateForum()
    {
        var guestId = _loggedInUser.Id;
        var question = MessageBox.Show("Are You sure You want to create this forum?", "Forum Creation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (question == DialogResult.Yes)
        {
            var forum = _forumService.OpenForum(ForumName, SelectedLocation, guestId, FirstComment);

            System.Windows.MessageBox.Show("Forum created successfully!", "Success", MessageBoxButton.OK,
                MessageBoxImage.Information);
            GuestOverview.MainFrameInstance.Navigate(new ForumDetailPage(forum.Id, _loggedInUser));
        }
    }
    
    
    public System.Windows.Controls.TextBox NameTextBox { get; set; }
    public System.Windows.Controls.TextBox CommentTextBox { get; set; }
    public System.Windows.Controls.ComboBox LocationComboBox { get; set; }
    private bool _isDemoActive = false;
    private System.Windows.Threading.DispatcherTimer _demoTimer;
    private int _demoStep = 0;
    public bool ShowStopDemoButton => IsDemoRunning;
    private bool _isDemoRunning = false;
    public bool IsDemoRunning
    {
        get => _isDemoRunning;
        set 
        { 
            if (SetProperty(ref _isDemoRunning, value))
            {
                OnPropertyChanged(nameof(ShowStopDemoButton));
            }
        }
    }
    private string _demoMessage;
    public string DemoMessage
    {
        get => _demoMessage;
        set => SetProperty(ref _demoMessage, value);
    }

    private string _originalName;
    private string _originalComment;
    private string _originalLocation;
    private bool _isButtonHighlighted;
    public bool IsButtonHighlighted
    {
        get => _isButtonHighlighted;
        set => SetProperty(ref _isButtonHighlighted, value);
    }
    public ICommand StopDemoCommand => new RelayCommand(_ => StopDemo());
    
     public void StartDemo()
        {
            if (_isDemoActive) return;
            _originalName = ForumName;
            _originalComment = FirstComment;
            _originalLocation = SelectedLocation;
            _isDemoActive = true;
            _demoStep = 0;
            IsDemoRunning = true;
            DemoMessage = "Demo started. Press 'Stop Demo' to exit demo mode.";

            _demoTimer = new System.Windows.Threading.DispatcherTimer();
            _demoTimer.Interval = TimeSpan.FromSeconds(5);
            _demoTimer.Tick += DemoTick;
            _demoTimer.Start();
        }

        public void StopDemo()
        {
            if (!_isDemoActive) return;
            _isDemoActive = false;
            _demoTimer?.Stop();
            _demoTimer.Tick -= DemoTick;
            ForumName=_originalName;
            FirstComment=_originalComment;
            SelectedLocation=_originalLocation;
            LocationComboBox.SelectedItem = _originalLocation; 
            IsDemoRunning = false;
            DemoMessage = string.Empty;
            _forceEnableSubmit = false;
            OnPropertyChanged(nameof(CanSubmit));

        }

        private void ClearInputs()
        {
            ForumName = ""; 
            FirstComment = "";
            SelectedLocation = null;
            LocationComboBox.SelectedItem = null; 
        }

        private async void DemoTick(object sender, EventArgs e)
        {
            if (!_isDemoActive) return;

            switch (_demoStep)
            {
                case 0:
                    _forceEnableSubmit = false;
                    OnPropertyChanged(nameof(CanSubmit));
                    CommandManager.InvalidateRequerySuggested();

                    ClearInputs();
                    DemoMessage = "Selecting location from the list...";
                    await SimulateComboBoxSelection(LocationComboBox, "Madrid, Spain", 500);
                    break;
                case 1:
                    DemoMessage = "Entering forum name...";
                    await SimulateTextTyping(NameTextBox, "Spain Thoughts", 150);
                    break;
                case 2:
                    DemoMessage = "Entering first comment...";
                    await SimulateTextTyping(CommentTextBox, "Hello", 300);
                    _forceEnableSubmit = true;
                    OnPropertyChanged(nameof(CanSubmit));
                    CommandManager.InvalidateRequerySuggested();

                    break;
                case 3:
                    DemoMessage = "Submitting forum...";
                    IsButtonHighlighted = true;
                    await ShowAutoClosingMessage("Forum created successfully!", "Success", 2000);
                    await Task.Delay(1800);
                    IsButtonHighlighted= false;
                    break;
                    
            }
            // Ciklican demo
            _demoStep++;
            if (_demoStep > 3) _demoStep = 0;
        }

        
        private async Task SimulateTextTyping(System.Windows.Controls.TextBox textBox, string text, int delay)
        {
            textBox.Text = string.Empty;
            foreach (char c in text)
            {
                textBox.Text += c;
                await Task.Delay(delay);
            }
        }

        private async Task SimulateComboBoxSelection(System.Windows.Controls.ComboBox comboBox, string selectedItemContent, int delay)
        {
            comboBox.IsDropDownOpen = true;
            await Task.Delay(delay);

            var item = comboBox.Items.OfType<object>().FirstOrDefault(i => i.ToString() == selectedItemContent);
            if (item != null)
            {
                comboBox.SelectedItem = item;
                await Task.Delay(delay);
            }

            comboBox.IsDropDownOpen = false;
        }
        
        //demo-pri submitovanju prikazati poruku koja se sama  zatvori(samo radi simulacije)
        private async Task ShowAutoClosingMessage(string message, string title, int milliseconds)
        {
            var win = new Window
            {
                Title = title,
                Content = new TextBlock 
                { 
                    Text = message, 
                    Margin = new Thickness(20), 
                    FontSize = 14 
                },
                Width = 300,
                Height = 120,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.ToolWindow
            };

            win.Show();
            await Task.Delay(milliseconds);
            win.Close();
        }


}