using System;

namespace Variant4
{
    class MatrixContainer
    {
        private int[,] data;

        // Виправляємо: властивості мають обчислюватися динамічно
        public int Rows => data.GetLength(0);
        public int Columns => data.GetLength(1);

        public MatrixContainer(int rows, int columns)
        {
            data = new int[rows, columns];
        }

        // Індексатор
        public int this[int i, int j]
        {
            get
            {
                // Додано пропущений &&
                if (i >= 0 && i < Rows && j >= 0 && j < Columns)
                {
                    return data[i, j];
                }
                else
                {
                    Console.WriteLine($"\n[Помилка]: Індекс [{i},{j}] за межами масиву!");
                    return 0;
                }
            }
            set
            {
                if (i >= 0 && i < Rows && j >= 0 && j < Columns)
                {
                    data[i, j] = value;
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. Створюємо матрицю 3x3
            MatrixContainer myMatrix = new MatrixContainer(3, 3);

            // 2. Отримання розмірів
            Console.WriteLine($"Створено масив розміром: {myMatrix.Rows}x{myMatrix.Columns}");

            // 3. Заповнення
            int count = 1;
            for (int i = 0; i < myMatrix.Rows; i++)
            {
                for (int j = 0; j < myMatrix.Columns; j++)
                {
                    myMatrix[i, j] = count++;
                }
            }

            // 4. Вивід
            Console.WriteLine("\nВміст масиву:");
            for (int i = 0; i < myMatrix.Rows; i++)
            {
                for (int j = 0; j < myMatrix.Columns; j++)
                {
                    Console.Write(myMatrix[i, j] + "\t");
                }
                Console.WriteLine();
            }


            Console.WriteLine("\nТест захисту (спроба звернутися до [5,5]):");
            int invalidValue = myMatrix[5, 5];

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}

