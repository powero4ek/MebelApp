using System.Globalization;

namespace Komfort.Services
{
    /// <summary>Единая культура для вывода чисел (запятая как разделитель дробной части).</summary>
    public static class AppCulture
    {
        public static readonly CultureInfo Russian = new CultureInfo("ru-RU");
    }
}
