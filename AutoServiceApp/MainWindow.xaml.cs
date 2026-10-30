using System;
using System.Windows;
using AutoServiceApp.Pages;
using AutoServiceApp.Services;

namespace AutoServiceApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Navigator.Frame = MainFrame;
            Session.Changed += (s, e) => UpdateMenu();
            UpdateMenu();
            Navigator.Go(new LoginPage());
        }

        /// <summary>Показывает только те пункты меню, которые доступны текущей роли.</summary>
        private void UpdateMenu()
        {
            NewOrderButton.Visibility = Session.CanCreateOrder ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = Session.CanViewOrders ? Visibility.Visible : Visibility.Collapsed;
            UsersButton.Visibility = Session.CanManageUsers ? Visibility.Visible : Visibility.Collapsed;

            if (Session.IsAuthorized)
            {
                UserText.Text = Session.CurrentUser.Login + " (" + Session.CurrentUser.RoleName + ")";
                LoginButton.Content = "Выйти";
            }
            else
            {
                UserText.Text = "Гость";
                LoginButton.Content = "Войти";
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (Session.IsAuthorized)
            {
                var answer = MessageBox.Show("Выйти из учётной записи?", "Выход",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (answer != MessageBoxResult.Yes) return;
                Session.SignOut();
            }
            Navigator.Go(new LoginPage());
        }

        private void ServicesButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.Go(new ServicesPage());
        }

        private void NewOrderButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.GoIfAllowed(Session.CanCreateOrder, () => new OrderEditPage(null));
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.GoIfAllowed(Session.CanViewOrders, () => new OrdersPage());
        }

        private void UsersButton_Click(object sender, RoutedEventArgs e)
        {
            Navigator.GoIfAllowed(Session.CanManageUsers, () => new UsersPage());
        }
    }
}
