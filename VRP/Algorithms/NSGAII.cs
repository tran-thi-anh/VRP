using VRP.Models;

namespace VRP.Algorithms
{
    public class NSGAII
    {
        private List<Node> _nodes;
        private double[,] _distMatrix;
        private int _populationSize = 50; // Số lượng cá thể trong 1 thế hệ

        public NSGAII(List<Node> nodes, double[,] distMatrix)
        {
            _nodes = nodes;
            _distMatrix = distMatrix;
        }

        // Bước 1: Khởi tạo quần thể ngẫu nhiên
        public void InitializePopulation()
        {
            // Tạo ra các phương án đi đường ngẫu nhiên
        }

        // Bước 2: Đánh giá (Fitness) 
        // Cô giáo dặn phải nắm vững tham số: Quãng đường, thời gian, sức chứa
        public void Evaluate()
        {
            // Tính tổng quãng đường của từng phương án
            // Kiểm tra xem có vi phạm ReadyTime/DueTime không
        }

        // Bước 3: Lai ghép và Đột biến (Crossover & Mutation)
        // Đây là phần "Giai đoạn 2" cô nhắc tới
    }
}