using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace uchpr2.Pages
{
    public partial class EditAdPage : Page
    {
        private ad _currentAd = new ad();

        public EditAdPage(ad selectedAd)
        {
            InitializeComponent();

            if (selectedAd != null)
            {
                _currentAd = selectedAd;
                PageTitle.Text = "Редактирование объявления";
            }
            else
            {
                _currentAd = new ad();
                _currentAd.user_id = AuthPage.CurrentUserId;
                PageTitle.Text = "Создание объявления";
            }

            DataContext = _currentAd;
            LoadComboBoxData();
        }

        private void LoadComboBoxData()
        {
            CityComboBox.ItemsSource = Entities.GetContext().city.ToList();
            CategoryComboBox.ItemsSource = Entities.GetContext().category.ToList();
            TypeComboBox.ItemsSource = Entities.GetContext().type.ToList();
            StatusComboBox.ItemsSource = Entities.GetContext().status.ToList();
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StatusComboBox.SelectedItem is status selectedStatus && selectedStatus.id == 2)
            {
                ProfitPanel.Visibility = Visibility.Visible;
                if (!string.IsNullOrEmpty(PriceTextBox.Text) && int.TryParse(PriceTextBox.Text, out int price))
                {
                    ProfitTextBox.Text = price.ToString();
                }
            }
            else
            {
                ProfitPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(_currentAd.title))
                errors.AppendLine("Укажите название");
            if (string.IsNullOrWhiteSpace(_currentAd.description))
                errors.AppendLine("Укажите описание");
            if (_currentAd.price <= 0)
                errors.AppendLine("Укажите корректную цену");
            if (_currentAd.city_id == 0)
                errors.AppendLine("Выберите город");
            if (_currentAd.category_id == 0)
                errors.AppendLine("Выберите категорию");
            if (_currentAd.type_id == 0)
                errors.AppendLine("Выберите тип");
            if (_currentAd.status_id == 0)
                errors.AppendLine("Выберите статус");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (_currentAd.status_id == 2)
            {
                if (!int.TryParse(ProfitTextBox.Text, out int profit) || profit < 0)
                {
                    MessageBox.Show("Укажите корректную сумму завершения");
                    return;
                }
                _currentAd.price = profit;
            }

            if (_currentAd.id == 0)
            {
                _currentAd.post_date = DateTime.Today;
                Entities.GetContext().ad.Add(_currentAd);
            }

            try
            {
                Entities.GetContext().SaveChanges();
                MessageBox.Show("Сохранено успешно!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}