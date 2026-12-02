using Komfort.Services;

namespace Komfort.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public int Article { get; set; }

        public int ProductTypeId { get; set; }

        public string ProductTypeName { get; set; }

        public string Name { get; set; }

        public decimal MinPartnerPrice { get; set; }

        public int MaterialTypeId { get; set; }

        public string MaterialTypeName { get; set; }

        public int ManufacturingTimeHours { get; set; }

        public string TitleText => ProductTypeName + " | " + Name;

        public string ArticleText => "Артикул: " + Article;

        public string PriceText =>
            "Минимальная стоимость для партнера: " + MinPartnerPrice.ToString("N2", AppCulture.Russian) + " руб.";

        public string MaterialText => "Основной материал: " + MaterialTypeName;

        public string ManufacturingTimeText => "Время изготовления: " + ManufacturingTimeHours + " ч";
    }
}
