
//  模型是业务/界面的数据形状
namespace SmartParking.Models
{
    /// <summary>
    /// 区域模型
    /// </summary>
    public class AreaModel
    {
        public string ParentId { get; set; }
        public string AreaId { get; set; }
        public string AreaName { get; set; }
    }
}
