using System.Windows;
using System.Windows.Controls;
using AutoServiceApp.Pages;

namespace AutoServiceApp.Services
{
    /// <summary>Навигация между страницами главного окна с проверкой прав доступа.</summary>
    public static class Navigator
    {
        public static Frame Frame { get; set; }

        public static void Go(Page page)
        {
            if (Frame != null) Frame.Navigate(page);
        }

        public static void Back()
        {
            if (Frame != null && Frame.CanGoBack) Frame.GoBack();
            else Go(new ServicesPage());
        }

        /// <summary>Открывает страницу, только если у пользователя есть право, иначе предлагает войти.</summary>
        public static void GoIfAllowed(bool allowed, System.Func<Page> createPage)
        {
            if (allowed)
            {
                Go(createPage());
                return;
            }
            MessageBox.Show("Недостаточно прав для этого раздела. Войдите под подходящей учётной записью.",
                "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
            if (!Session.IsAuthorized) Go(new LoginPage());
        }
    }
}
