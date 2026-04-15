using System;
using System.Collections.Generic;
using System.Text;

namespace PracticeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            List<WORKER> workers = new List<WORKER>();
            Console.Write("Введите количество работников: ");
            int count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nВвод данных по работнику №{i + 1}");
                Console.Write("Введите фамилию и инициалы: ");
                string surnameAndInitials = Console.ReadLine();
                Console.Write("Введите должность: ");
                string position = Console.ReadLine();
                Console.Write("Введите заработную плату: ");
                decimal salary = decimal.Parse(Console.ReadLine());
                Console.Write("Введите год поступления на работу: ");
                int hireYear = int.Parse(Console.ReadLine());
                WORKER worker = new WORKER(surnameAndInitials, position,
                salary, hireYear);
                workers.Add(worker);
            }
            Console.WriteLine("\nСписок всех работников:");
            foreach (WORKER worker in workers)
            {
                worker.ShowInfo();
            }
            Console.Write("\nВведите стаж для отбора работников: ");
            int minExperience = int.Parse(Console.ReadLine());
            bool found = false;
            Console.WriteLine($"\nРаботники, чей стаж больше {minExperience} лет: ");
        foreach (WORKER worker in workers)
            {
                if (worker.HasExperienceMoreThan(minExperience))
                {
                    Console.WriteLine(worker.GetSurnameAndInitials());
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("Работников с указанным стажем не найдено.");
            }
            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }
    }
}