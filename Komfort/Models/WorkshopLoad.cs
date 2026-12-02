using Komfort.Services;

namespace Komfort.Models
{
    /// <summary>Цех, участвующий в производстве конкретной продукции.</summary>
    public class WorkshopLoad
    {
        public string WorkshopName { get; set; }

        public int StaffCount { get; set; }

        public double TimeHours { get; set; }

        public string TimeText => TimeHours.ToString("0.0#", AppCulture.Russian);
    }
}
