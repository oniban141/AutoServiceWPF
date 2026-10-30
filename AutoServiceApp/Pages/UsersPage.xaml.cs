using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AutoServiceApp.Data;
using AutoServiceApp.Models;
using AutoServiceApp.Services;

namespace AutoServiceApp.Pages
{
    /// <summary>Управление пользователями: назначение ролей и блокировка (только администратор).</summary>
    public partial class UsersPage : Page
    {
        private readonly UserRepository _users = new UserRepository();

        public UsersPage()
        {
            InitializeComponent();
            try
            {
                RoleBox.ItemsSource = _users.GetRoles();
                LoadUsers();
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = _users.GetAll();
        }

        private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ErrorText.Text = "";
            var user = UsersGrid.SelectedItem as User;
            SaveButton.IsEnabled = user != null;
            if (user == null) return;

            SelectedText.Text = "Пользователь: " + user.Login;
            RoleBox.SelectedValue = user.RoleID;
            ActiveBox.IsChecked = user.IsActive;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var user = UsersGrid.SelectedItem as User;
            if (user == null || RoleBox.SelectedValue == null)
            {
                ErrorText.Text = "Выберите пользователя и роль.";
                return;
            }

            int roleId = (int)RoleBox.SelectedValue;
            bool isActive = ActiveBox.IsChecked == true;

            // Администратор не может лишить прав самого себя
            if (user.UserID == Session.CurrentUser.UserID && (roleId != (int)UserRole.Admin || !isActive))
            {
                ErrorText.Text = "Нельзя снять роль администратора или заблокировать собственную учётную запись.";
                return;
            }
            // Роль «Клиент» требует связи с карточкой клиента
            if (roleId == (int)UserRole.Client && user.ClientID == null)
            {
                ErrorText.Text = "Роль «Клиент» можно назначить только пользователю, связанному с клиентом.";
                return;
            }

            try
            {
                int selectedId = user.UserID;
                _users.Update(user.UserID, roleId, isActive);
                LoadUsers();
                UsersGrid.SelectedItem = ((System.Collections.Generic.List<User>)UsersGrid.ItemsSource)
                    .FirstOrDefault(u => u.UserID == selectedId);
                MessageBox.Show("Изменения сохранены.", "Пользователи", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (AppDataException ex)
            {
                ErrorText.Text = ex.Message;
            }
        }
    }
}
