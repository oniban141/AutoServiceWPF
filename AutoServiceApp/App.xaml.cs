using System.Windows;
using System.Windows.Threading;

namespace AutoServiceApp
{
    public partial class App : Application
    {
        // Последний рубеж обработки ошибок: приложение не падает, а сообщает об ошибке
        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show("Произошла непредвиденная ошибка:\n" + e.Exception.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
