using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AutoServiceApp.Data;
using AutoServiceApp.Models;
using AutoServiceApp.Services;

namespace AutoServiceApp.Pages
{
    public partial class LoginPage : Page
    {
        private readonly UserRepository _users = new UserRepository();
        private int _failedAttempts;

        public LoginPage()
        {
            InitializeComponent();
            Loaded += (s, e) => LoginBox.Focus();
        }

        private void SignInButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";
            string login = LoginBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                User user = _users.Authenticate(login, password);
                if (user == null)
                {
                    _failedAttempts++;
                    ErrorText.Text = "Неверный логин или пароль. Попытка " + _failedAttempts + " из 3.";
                    PasswordBox.Clear();
                    if (_failedAttempts >= 3) BlockForAWhile();
                    return;
                }
                if (!user.IsActive)
                {
                    ErrorText.Text = "Учётная запись заблокирована. Обратитесь к администратору.";
                    return;
                }

                Session.SignIn(user);
                // Сотрудники сразу попадают к заказам, клиент – в каталог услуг
                if (Session.CanViewAllOrders) Navigator.Go(new OrdersPage());
                else Navigator.Go(new ServicesPage());
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }

        /// <summary>После трёх неудачных попыток кнопка входа блокируется на 10 секунд.</summary>
        private void BlockForAWhile()
        {
            SignInButton.IsEnabled = false;
            ErrorText.Text = "Слишком много неудачных попыток. Повторите через 10 секунд.";
            var timer = new System.Windows.Threading.DispatcherTimer { Interval = System.TimeSpan.FromSeconds(10) };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                _failedAttempts = 0;
                SignInButton.IsEnabled = true;
                ErrorText.Text = "";
            };
            timer.Start();
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && SignInButton.IsEnabled) SignInButton_Click(sender, e);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.Go(new RegisterPage());
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignOut();
            Navigator.Go(new ServicesPage());
        }
    }
}
