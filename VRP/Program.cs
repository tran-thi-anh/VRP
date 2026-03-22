using System;
using System.Collections.Generic;
using VRP.Models;
using VRP.Services;

namespace VRP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- CHUONG TRINH TOI UU HOA VRP ---");

            // 1. Chỉ định đường dẫn file dữ liệu
            string filePath = "Data/input_small.json";

            // 2. Nạp dữ liệu khách hàng
            List<Node> nodes = DataLoader.LoadData(filePath);

            if (nodes.Count == 0)
            {
                Console.WriteLine("Loi: Khong tim thay du lieu hoac file JSON bi sai dinh dang!");
                return;
            }

            Console.WriteLine($"Da nap thanh cong {nodes.Count} diem (bao gom kho va khach hang).");

            // 3. Tinh ma tran khoang cach (Phan co giao rat coi trong)
            double[,] matrix = DistanceCalculator.BuildMatrix(nodes);

            // 4. In ma tran ra man hinh de chup anh dua vao bao cao
            Console.WriteLine("\nMa tran khoang cach giua cac diem (dij):");
            for (int i = 0; i < nodes.Count; i++)
            {
                for (int j = 0; j < nodes.Count; j++)
                {
                    Console.Write(matrix[i, j].ToString("0.00").PadLeft(8));
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nNhan phim bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}