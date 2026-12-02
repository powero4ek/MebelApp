using System;
using System.Collections.Generic;

namespace Komfort.Services
{
    public static class ProductionCalculator
    {
        /// <summary>
        /// Время изготовления продукции = сумма времени во всех цехах.
        /// Результат — целое неотрицательное число часов (округление вверх).
        /// </summary>
        public static int CalculateManufacturingTimeHours(IEnumerable<double> workshopTimesHours)
        {
            if (workshopTimesHours == null)
            {
                return 0;
            }

            double totalHours = 0;

            foreach (double workshopTime in workshopTimesHours)
            {
                if (workshopTime > 0)
                {
                    totalHours += workshopTime;
                }
            }

            // Предварительное округление убирает погрешность double (например, 8.000000000001 не должно давать 9)
            double roundedTotal = Math.Round(totalHours, 6);

            return (int)Math.Ceiling(roundedTotal);
        }
    }
}
