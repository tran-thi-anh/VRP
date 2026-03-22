using VRP.Models;

namespace VRP.Services
{
    public static class DistanceCalculator
    {
        // Tính khoảng cách Euclid giữa 2 điểm
        public static double GetDistance(Node a, Node b)
        {
            return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
        }

        // Tạo ma trận khoảng cách cho tất cả các điểm (Dùng cho Chương 1)
        public static double[,] BuildMatrix(List<Node> nodes)
        {
            int n = nodes.Count;
            double[,] matrix = new double[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = Math.Round(GetDistance(nodes[i], nodes[j]), 2);
                }
            }
            return matrix;
        }
    }
}