using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AutoServiceApp.Data;
using AutoServiceApp.Services;

namespace AutoServiceApp.Pages
{
    public partial class RegisterPage : Page
    {
        private readonly UserRepository _users = new UserRepository();

        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка всех полей формы: ошибки собираются в один список
            var errors = new List<string>
            {
                Validator.Login(LoginBox.Text),
                Validator.Password(PasswordBox.Password),
                PasswordBox.Password != ConfirmBox.Password ? "Пароли не совпадают." : null,
                Validator.FullName(FullNameBox.Text),
                Validator.Phone(PhoneBox.Text),
                Validator.Email(EmailBox.Text)
            }.Where(x => x != null).ToList();

            if (errors.Count > 0)
            {
                ErrorText.Text = string.Join("\n", errors);
                return;
            }

            ErrorText.Text = "";
            try
            {
                if (_users.LoginExists(LoginBox.Text))
                {
                    ErrorText.Text = "Пользователь с таким логином уже существует.";
                    return;
                }
                if (_users.PhoneExists(PhoneBox.Text))
                {
                    ErrorText.Text = "Клиент с таким телефоном уже зарегистрирован.";
                    return;
                }

                _users.RegisterClient(LoginBox.Text, PasswordBox.Password, FullNameBox.Text,
                    PhoneBox.Text, EmailBox.Text);

                MessageBox.Show("Регистрация выполнена. Теперь можно войти.", "Регистрация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Navigator.Go(new LoginPage());
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.Go(new LoginPage());
        }
    }
}
