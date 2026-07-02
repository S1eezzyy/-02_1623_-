using System;

namespace TransportTaskMinElement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== РЕШЕНИЕ ТРАНСПОРТНОЙ ЗАДАЧИ ===");
            Console.WriteLine("Метод: минимальных элементов (наименьшей стоимости)\n");

            // Исходные данные из таблицы
            int[] supplies = { 20, 45, 24, 31, 30 }; // Запасы
            int[] demands = { 65, 44, 41 };          // Потребности

            int[,] costs = {
                { 5, 4, 6 },
                { 7, 3, 3 },
                { 9, 5, 2 },
                { 3, 2, 5 },
                { 4, 7, 1 }
            };

            int rows = supplies.Length;
            int cols = demands.Length;

            // Проверка сбалансированности
            int totalSupply = 0, totalDemand = 0;
            foreach (var s in supplies) totalSupply += s;
            foreach (var d in demands) totalDemand += d;

            if (totalSupply != totalDemand)
            {
                Console.WriteLine($"ОШИБКА: Задача не сбалансирована!");
                Console.WriteLine($"Сумма запасов = {totalSupply}, Сумма потребностей = {totalDemand}");
                return;
            }

            Console.WriteLine($"Сумма запасов = {totalSupply}, Сумма потребностей = {totalDemand} - баланс соблюдён\n");

            // Копируем данные для изменения
            int[] remainingSupply = (int[])supplies.Clone();
            int[] remainingDemand = (int[])demands.Clone();
            int[,] plan = new int[rows, cols];
            bool[,] used = new bool[rows, cols];

            int totalCost = 0;
            int allocatedCells = 0;

            Console.WriteLine("Начальная матрица тарифов:");
            PrintMatrix(costs, supplies, demands);
            Console.WriteLine("\n--- ПОСТРОЕНИЕ ОПОРНОГО ПЛАНА ---\n");

            // Основной цикл метода минимальных элементов
            while (allocatedCells < rows + cols - 1)
            {
                // Находим минимальный тариф среди незадействованных клеток
                int minCost = int.MaxValue;
                int minRow = -1, minCol = -1;

                for (int i = 0; i < rows; i++)
                {
                    if (remainingSupply[i] == 0) continue;
                    for (int j = 0; j < cols; j++)
                    {
                        if (remainingDemand[j] == 0) continue;
                        if (used[i, j]) continue;

                        if (costs[i, j] < minCost)
                        {
                            minCost = costs[i, j];
                            minRow = i;
                            minCol = j;
                        }
                    }
                }

                // Если не нашли - выходим
                if (minRow == -1 || minCol == -1) break;

                // Определяем объём поставки
                int x = Math.Min(remainingSupply[minRow], remainingDemand[minCol]);
                plan[minRow, minCol] = x;
                used[minRow, minCol] = true;

                remainingSupply[minRow] -= x;
                remainingDemand[minCol] -= x;

                totalCost += x * costs[minRow, minCol];
                allocatedCells++;

                Console.WriteLine($"Поставка {x} ед. из завода {minRow + 1} в поликлинику {minCol + 1} (тариф = {costs[minRow, minCol]})");
            }

            // Проверка: все ли клетки заполнены (вырожденность)
            if (allocatedCells < rows + cols - 1)
            {
                Console.WriteLine("\n⚠️ ВНИМАНИЕ: Получен вырожденный план (недостаточно базисных клеток)");
                Console.WriteLine($"Требуется {rows + cols - 1}, получено {allocatedCells}");
            }

            Console.WriteLine("\n--- РЕЗУЛЬТАТ ---");
            Console.WriteLine("\nОпорный план (матрица перевозок):");
            PrintPlan(plan, supplies, demands);

            Console.WriteLine($"\nОбщая стоимость перевозок: {totalCost} д.е.");

            // Дополнительная проверка
            Console.WriteLine("\n--- ПРОВЕРКА ---");
            Console.WriteLine("Сумма по строкам (фактические запасы):");
            for (int i = 0; i < rows; i++)
            {
                int rowSum = 0;
                for (int j = 0; j < cols; j++)
                    rowSum += plan[i, j];
                Console.WriteLine($"Завод {i + 1}: {rowSum} из {supplies[i]}");
            }

            Console.WriteLine("\nСумма по столбцам (фактические потребности):");
            for (int j = 0; j < cols; j++)
            {
                int colSum = 0;
                for (int i = 0; i < rows; i++)
                    colSum += plan[i, j];
                Console.WriteLine($"Поликлиника {j + 1}: {colSum} из {demands[j]}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // Вспомогательный метод для вывода матрицы тарифов
        static void PrintMatrix(int[,] costs, int[] supplies, int[] demands)
        {
            int rows = costs.GetLength(0);
            int cols = costs.GetLength(1);

            Console.Write("      ");
            for (int j = 0; j < cols; j++)
                Console.Write($"  П{j + 1,3} ");
            Console.WriteLine("  | Запасы");

            Console.Write("------");
            for (int j = 0; j < cols; j++)
                Console.Write("-------");
            Console.WriteLine("-------");

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"З{i + 1}  |");
                for (int j = 0; j < cols; j++)
                    Console.Write($"  {costs[i, j],3} ");
                Console.WriteLine($" |  {supplies[i],3}");
            }

            Console.Write("------");
            for (int j = 0; j < cols; j++)
                Console.Write("-------");
            Console.WriteLine("-------");

            Console.Write("Потребн.");
            for (int j = 0; j < cols; j++)
                Console.Write($"  {demands[j],3} ");
            Console.WriteLine();
        }

        // Вспомогательный метод для вывода плана перевозок
        static void PrintPlan(int[,] plan, int[] supplies, int[] demands)
        {
            int rows = plan.GetLength(0);
            int cols = plan.GetLength(1);

            Console.Write("      ");
            for (int j = 0; j < cols; j++)
                Console.Write($"  П{j + 1,3} ");
            Console.WriteLine("  | Запасы");

            Console.Write("------");
            for (int j = 0; j < cols; j++)
                Console.Write("-------");
            Console.WriteLine("-------");

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"З{i + 1}  |");
                for (int j = 0; j < cols; j++)
                    Console.Write($"  {plan[i, j],3} ");
                Console.WriteLine($" |  {supplies[i],3}");
            }

            Console.Write("------");
            for (int j = 0; j < cols; j++)
                Console.Write("-------");
            Console.WriteLine("-------");

            Console.Write("Потребн.");
            for (int j = 0; j < cols; j++)
                Console.Write($"  {demands[j],3} ");
            Console.WriteLine();
        }
    }
}