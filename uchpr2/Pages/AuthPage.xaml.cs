using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace uchpr2.Pages
{
    public partial class AuthPage : Page
    {
        public static int CurrentUserId;

        public AuthPage()
        {
            InitializeComponent();
        }

        private void ButtonEnter_OnClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxLogin.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            var user = Entities.GetContext().user
                .FirstOrDefault(u => u.login == TextBoxLogin.Text && u.password == PasswordBox.Password);

            if (user == null)
            {
                MessageBox.Show("Пользователь с такими данными не найден!");
            }
            else
            {
                CurrentUserId = user.id;
                MessageBox.Show("Пользователь успешно найден!");
                NavigationService.Navigate(new MainPage());
            }
        }
    }
}