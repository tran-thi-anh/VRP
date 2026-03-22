namespace VRP.Models
{
    public enum NodeType { Depot, Customer }

    public class Node
    {
        public int Id { get; set; }
        public NodeType Type { get; set; } // 0 là Kho, 1 là Khách hàng
        public double X { get; set; }
        public double Y { get; set; }

        // Tham số quan trọng từ bài báo
        public double Demand { get; set; }      // Nhu cầu hàng hóa
        public double ReadyTime { get; set; }   // Giờ bắt đầu (Ví dụ: 480 là 8h sáng)
        public double DueTime { get; set; }     // Giờ kết thúc (Ví dụ: 600 là 10h sáng)
        public double ServiceTime { get; set; } // Thời gian phục vụ tại điểm
    }
}