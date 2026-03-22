using Newtonsoft.Json;
using VRP.Models; // Sửa từ VRP_Project.Models thành VRP.Models

namespace VRP.Services // Sửa cho khớp với tên Project của bạn
{
    public static class DataLoader
    {
        public static List<Node> LoadData(string filePath)
        {
            if (!File.Exists(filePath)) return new List<Node>();

            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Node>>(json);
        }
    }
}