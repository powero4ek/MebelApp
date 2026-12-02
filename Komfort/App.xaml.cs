using System.Windows;
using System.Windows.Threading;

namespace Komfort
{
    public partial class App : Application
    {
        public App()
        {
            DispatcherUnhandledException += OnDispatcherUnhandledException;
        }

        // Последняя линия защиты: непредвиденная ошибка не должна приводить к аварийному завершению
        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                "В приложении произошла непредвиденная ошибка. Повторите действие. " +
                "Если ошибка повторяется, перезапустите приложение.\n\nПодробности: " + e.Exception.Message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }
    }
}
