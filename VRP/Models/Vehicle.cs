namespace VRP.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public double Capacity { get; set; }
        public double CurrentLoad { get; set; }
        public List<int> Route { get; set; } = new List<int>(); // Lưu danh sách Id các điểm đi qua

        public Vehicle(int id, double capacity)
        {
            Id = id;
            Capacity = capacity;
        }
    }
}