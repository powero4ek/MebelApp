using System;
using Komfort.Data;

namespace Komfort.Services
{
    public static class RawMaterialCalculator
    {
        public const int InvalidResult = -1;

        /// <summary>
        /// Количество сырья для производства заданного количества продукции с учётом потерь.
        /// Возвращает -1, если типы не найдены или данные некорректны.
        /// </summary>
        public static int CalculateRawMaterialAmount(
            int productTypeId,
            int materialTypeId,
            int productQuantity,
            double firstParameter,
            double secondParameter)
        {
            if (!AreArgumentsValid(productTypeId, materialTypeId, productQuantity, firstParameter, secondParameter))
            {
                return InvalidResult;
            }

            try
            {
                ProductRepository repository = new ProductRepository();
                double? productTypeCoefficient = repository.GetProductTypeCoefficient(productTypeId);
                double? materialLossPercent = repository.GetMaterialLossPercent(materialTypeId);

                if (!productTypeCoefficient.HasValue || !materialLossPercent.HasValue)
                {
                    return InvalidResult;
                }

                return CalculateWithCoefficients(
                    productTypeCoefficient.Value,
                    materialLossPercent.Value,
                    productQuantity,
                    firstParameter,
                    secondParameter);
            }
            catch (Exception)
            {
                return InvalidResult;
            }
        }

        /// <summary>Расчёт по уже известным коэффициенту типа продукции и проценту потерь (без обращения к БД).</summary>
        public static int CalculateWithCoefficients(
            double productTypeCoefficient,
            double materialLossPercent,
            int productQuantity,
            double firstParameter,
            double secondParameter)
        {
            if (productQuantity <= 0 || !IsPositiveNumber(firstParameter) || !IsPositiveNumber(secondParameter))
            {
                return InvalidResult;
            }

            if (!IsPositiveNumber(productTypeCoefficient) || double.IsNaN(materialLossPercent) || materialLossPercent < 0)
            {
                return InvalidResult;
            }

            double amountPerUnit = firstParameter * secondParameter * productTypeCoefficient;
            double amountWithLoss = amountPerUnit * productQuantity * (1 + materialLossPercent);

            // Округление до 6 знаков гасит погрешность double, затем целое вверх: сырья не должно не хватить
            double roundedAmount = Math.Ceiling(Math.Round(amountWithLoss, 6));

            if (double.IsInfinity(roundedAmount) || roundedAmount > int.MaxValue)
            {
                return InvalidResult;
            }

            return (int)roundedAmount;
        }

        private static bool AreArgumentsValid(
            int productTypeId,
            int materialTypeId,
            int productQuantity,
            double firstParameter,
            double secondParameter)
        {
            return productTypeId > 0
                && materialTypeId > 0
                && productQuantity > 0
                && IsPositiveNumber(firstParameter)
                && IsPositiveNumber(secondParameter);
        }

        private static bool IsPositiveNumber(double value)
        {
            return value > 0 && !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
