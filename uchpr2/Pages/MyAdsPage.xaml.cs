using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace uchpr2.Pages
{
    public partial class MyAdsPage : Page
    {
        private int currentUserId;

        public MyAdsPage(int userId)
        {
            InitializeComponent();
            currentUserId = userId;

            var statuses = Entities.GetContext().status.ToList();

            statuses.Insert(0, new status { id = 0, name = "Все" });

            StatusFilter.ItemsSource = statuses;
            StatusFilter.SelectedIndex = 0;

            UpdateAds();
            this.IsVisibleChanged += Page_IsVisibleChanged;
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                Entities.GetContext().ChangeTracker.Entries().ToList().ForEach(x => x.Reload());
                UpdateAds();
            }
        }

        private void UpdateAds()
        {
            var currentAds = Entities.GetContext().ad.Where(a => a.user_id == currentUserId).ToList();

            if (StatusFilter.SelectedItem is status selectedStatus && selectedStatus.id != 0)
            {
                currentAds = currentAds.Where(a => a.status_id == selectedStatus.id).ToList();
            }

            var completedAds = Entities.GetContext().ad.Where(a => a.user_id == currentUserId && a.status_id == 2).ToList();
            int totalProfit = (int)completedAds.Sum(a => a.price);

            ProfitText.Text = $"Общая прибыль: {totalProfit} ₽";
            ProfitText.Visibility = Visibility.Visible;

            AdsListView.ItemsSource = currentAds;
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => UpdateAds();

        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditAdPage(null));
        }

        private void AdsListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (AdsListView.SelectedItem is ad selectedAd)
            {
                NavigationService.Navigate(new EditAdPage(selectedAd));
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is ad selectedAd)
            {
                if (MessageBox.Show($"Удалить объявление \"{selectedAd.title}\"?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    var db = Entities.GetContext();
                    db.ad.Remove(db.ad.Find(selectedAd.id));
                    db.SaveChanges();
                    UpdateAds();
                }
            }
        }
    }
}