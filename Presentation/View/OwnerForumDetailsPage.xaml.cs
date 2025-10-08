using BookingApp.Domain.Model;
using BookingApp.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Model;

namespace BookingApp.Presentation.View
{
    public partial class OwnerForumDetailsPage : Page
    {
        private readonly ForumService _forumService;
        private readonly ForumCommentService _forumCommentService;
        private readonly UserService _userService;
        private readonly User _loggedInUser;
        private readonly Forum _forum;

        public ObservableCollection<ForumCommentViewModel> Comments { get; set; }

        public OwnerForumDetailsPage(Forum forum, User loggedInUser)
        {
            InitializeComponent();

            _forum = forum;
            _loggedInUser = loggedInUser;

            _forumService = new ForumService();
            _forumCommentService = new ForumCommentService();
            _userService = new UserService();

            LoadForumData();
        }
        
        private void LoadForumData()
        {
            // 🔹 Učitaj komentare sa statusom boravka gosta
            Comments = new ObservableCollection<ForumCommentViewModel>(
                _forumCommentService.GetByForumId(_forum.Id)
                    .Select(CreateViewModelWithVisitStatus)
            );
            CommentsList.ItemsSource = Comments;

            // 🔹 Postavi naslov i lokaciju
            ForumNameTextBlock.Text = _forum.Name;
            ForumLocationTextBlock.Text = _forum.Location;

            // 🔹 Proveri da li vlasnik ima smeštaj na lokaciji
            bool canComment = _forumCommentService.OwnerHasAccommodationOnLocation(_loggedInUser.Id, _forum.Location);

            // 🔹 Omogući / onemogući dugme za komentarisanje
            PostCommentButton.IsEnabled = canComment;

            // 🔹 Prikaži poruku ako ne može da komentariše
            InfoTextBlock.Visibility = canComment ? Visibility.Collapsed : Visibility.Visible;
        }

        // ✅ Proverava da li je korisnik koji je ostavio komentar stvarno bio na lokaciji
        private ForumCommentViewModel CreateViewModelWithVisitStatus(ForumComment comment)
        {
            // Primer: _forum.Location = "Belgrade, Serbia"
            var locationParts = _forum.Location.Split(',', StringSplitOptions.TrimEntries);

            string city = locationParts.Length > 0 ? locationParts[0] : "";
            string country = locationParts.Length > 1 ? locationParts[1] : "";

            // Poziv servisa
            bool hasVisited = _forumCommentService.HasGuestVisitedLocation(
                comment.UserId,
                city,
                country
            );
            
            var vm = new ForumCommentViewModel(comment, _loggedInUser.Id)
            {
                UserName = _userService.GetUserById(comment.UserId)?.Username ?? "Nepoznato",
                HasVisitedLocation = hasVisited
            };

            // ako je gost bio, ne može da se prijavi
            if (hasVisited)
                vm.CanReport = false;

            return vm;
        }


        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            AddComment(NewCommentTextBox.Text.Trim());
        }

        private void ReportComment_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ForumCommentViewModel vm)
            {
                if (vm.IsOwnerComment)
                {
                    button.IsEnabled = false;
                    return;
                }
                
                // ❌ spreči prijavu ako je gost bio na lokaciji
                if (vm.HasVisitedLocation)
                {
                    MessageBox.Show("Ne možete prijaviti komentar gosta koji je bio na lokaciji.", "Obaveštenje");
                    button.IsEnabled = false;
                    return;
                }

                var comment = _forumCommentService.GetById(vm.Id);

                // 🔹 Ako je već prijavio — blokiraj
                if (comment.ReportedByUserIds.Contains(_loggedInUser.Id))
                {
                    MessageBox.Show("Već ste prijavili ovaj komentar.", "Obaveštenje");
                    button.IsEnabled = false;
                    return;
                }

                // 🔹 Prijavi komentar
                _forumCommentService.ReportComment(vm.Id, _loggedInUser.Id);

                var updated = _forumCommentService.GetById(vm.Id);
                vm.ReportCount = updated.ReportCount;
                vm.CanReport = false;
            }
        }

        public void AddComment(string text)
        {
            if (!IsValidComment(text))
                return;

            if (!CanAddComment())
                return;

            var comment = CreateComment(text);
            SaveComment(comment);
            AddCommentToCollection(comment);

            NewCommentTextBox.Text = ""; // očisti textbox
        }

        private bool IsValidComment(string text)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > 300)
            {
                MessageBox.Show("Komentar mora biti između 1 i 300 karaktera.", "Greška");
                return false;
            }
            return true;
        }

        private bool CanAddComment()
        {
            if (!_forumCommentService.OwnerHasAccommodationOnLocation(_loggedInUser.Id, _forum.Location)
                || _forum.Status == Forum.ForumStatus.Closed)
            {
                MessageBox.Show("Ne možete dodati komentar jer nemate smeštaj na ovoj lokaciji ili je forum zatvoren.", "Greška");
                return false;
            }
            return true;
        }

        private ForumComment CreateComment(string text)
        {
            return new ForumComment
            {
                Id = _forumCommentService.GetNextId(),
                ForumId = _forum.Id,
                Text = text,
                CreationTime = DateTime.Now,
                UserType = "Owner",
                UserId = _loggedInUser.Id,
                IsHighlighted = true,
                IsReported = false,
                ReportCount = 0
            };
        }

        private void SaveComment(ForumComment comment)
        {
            _forumCommentService.Save(comment);
            _forum.Comments.Add(comment);
            _forumService.Update(_forum);
            _forumCommentService.UpdateForumUsefulness(_forum);
        }

        private void AddCommentToCollection(ForumComment comment)
        {
            var vm = CreateViewModelWithVisitStatus(comment);
            Comments.Add(vm);
        }
    }

    // ✅ ViewModel za komentar
    public class ForumCommentViewModel : INotifyPropertyChanged
    {
        private int _reportCount;
        public int ReportCount
        {
            get => _reportCount;
            set => SetField(ref _reportCount, value);
        }

        private bool _canReport;
        public bool CanReport
        {
            get => _canReport;
            set => SetField(ref _canReport, value);
        }

        private bool _hasVisitedLocation;
        public bool HasVisitedLocation
        {
            get => _hasVisitedLocation;
            set => SetField(ref _hasVisitedLocation, value);
        }

        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string UserName { get; set; }
        public string Text { get; set; }
        public DateTime CreationTime { get; set; }
        public bool IsOwnerComment { get; set; }
        public bool IsHighlighted { get; set; }
        
        public string StatusText
        {
            get
            {
                if (IsOwnerComment) return "🏠 Owner";
                if (HasVisitedLocation) return "✔ Stayed";
                return "❌ Never stayed";
            }
        }

        

        public ForumCommentViewModel(ForumComment comment, int currentUserId)
        {
            Id = comment.Id;
            DisplayName = comment.UserType == "Owner" ? "Owner" : "Guest";
            UserName = new UserService().GetUserById(comment.UserId)?.Username ?? "Nepoznato";
            Text = comment.Text;
            CreationTime = comment.CreationTime;
            ReportCount = comment.ReportCount;
            IsOwnerComment = comment.UserType == "Owner";
            IsHighlighted = comment.IsHighlighted;

            // dugme "Report" samo ako korisnik nije već prijavio
            CanReport = !comment.ReportedByUserIds.Contains(currentUserId);

            // 🚫 spreči prijavu komentara ako ga je ostavio vlasnik
            if (IsOwnerComment)
                CanReport = false;
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
