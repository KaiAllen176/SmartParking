namespace SmartParking.Models
{
    /// <summary>
    /// 卡片模型
    /// </summary>
    public class BoardModel
    {
        public string Icon { get; set; }
        public string Header { get; set; }
        public double Value { get; set; }
        public string Flag { get; set; }
        public double GrowingRate { get; set; }
        public string Color { get; set; }
    }
}
