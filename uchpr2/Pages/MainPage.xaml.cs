using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace uchpr2.Pages
{
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();

            var cities = Entities.GetContext().city.ToList();
            cities.Insert(0, new city { id = 0, name = "Все" });
            CityFilter.ItemsSource = cities;
            CityFilter.SelectedIndex = 0;

            var categories = Entities.GetContext().category.ToList();
            categories.Insert(0, new category { id = 0, name = "Все" });
            CategoryFilter.ItemsSource = categories;
            CategoryFilter.SelectedIndex = 0;

            var types = Entities.GetContext().type.ToList();
            types.Insert(0, new type { id = 0, name = "Все" });
            TypeFilter.ItemsSource = types;
            TypeFilter.SelectedIndex = 0;

            var currentAds = Entities.GetContext().ad.Where(a => a.status_id == 1).ToList();
            AdsListView.ItemsSource = currentAds;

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

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => UpdateAds();

        private void Filter_Changed(object sender, SelectionChangedEventArgs e) => UpdateAds();

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            CityFilter.SelectedIndex = 0;
            CategoryFilter.SelectedIndex = 0;
            TypeFilter.SelectedIndex = 0;
        }

        private void UpdateAds()
        {
            if (!IsInitialized)
            {
                return;
            }
            try
            {
                var currentAds = Entities.GetContext().ad.Where(a => a.status_id == 1).ToList();

                if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                {
                    currentAds = currentAds.Where(x =>
                    x.title.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
                }

                if (CityFilter.SelectedItem is city selectedCity && selectedCity.id != 0)
                {
                    currentAds = currentAds.Where(x => x.city_id == selectedCity.id).ToList();
                }

                if (CategoryFilter.SelectedItem is category selectedCat && selectedCat.id != 0)
                {
                    currentAds = currentAds.Where(x => x.category_id == selectedCat.id).ToList();
                }

                if (TypeFilter.SelectedItem is type selectedType && selectedType.id != 0)
                {
                    currentAds = currentAds.Where(x => x.type_id == selectedType.id).ToList();
                }

                AdsListView.ItemsSource = currentAds;
            }
            catch (Exception)
            {
            }
        }

        private void MyAdsButton_Click(object sender, RoutedEventArgs e)
        {
            if (AuthPage.CurrentUserId != 0)
            {
                NavigationService.Navigate(new MyAdsPage(AuthPage.CurrentUserId));
            }
            else
            {
                MessageBox.Show("Пользователь не авторизован");
            }
        }
    }
}