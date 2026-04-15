using System;
namespace PracticeApp
{
    public class WORKER
    {
        private string surnameAndInitials;
        private string position;
        private decimal salary;
        private int hireYear;
        // Конструктор по умолчанию
        public WORKER()
        {
            surnameAndInitials = "Не указано";
            position = "Не указано";
            salary = 0;
            hireYear = DateTime.Now.Year;
        }
        // Конструктор с параметрами
        public WORKER(string surnameAndInitials, string position, decimal
        salary, int hireYear)
        {
            this.surnameAndInitials = surnameAndInitials;
            this.position = position;
            this.salary = salary;
            this.hireYear = hireYear;
        }
        // Конструктор копирования
        public WORKER(WORKER other)
        {
            surnameAndInitials = other.surnameAndInitials;
            position = other.position;
            salary = other.salary;
            hireYear = other.hireYear;
        }
        // Деструктор
        ~WORKER()
        {
            // Освобождение ресурсов не требуется,
            // деструктор добавлен по условию задания
        }
        // Методы изменения полей
        public void SetSurnameAndInitials(string surnameAndInitials)
        {
            this.surnameAndInitials = surnameAndInitials;
        }
        public void SetPosition(string position)
        {
            this.position = position;
        }
        public void SetSalary(decimal salary)
        {
            this.salary = salary;
        }
        public void SetHireYear(int hireYear)
        {
            this.hireYear = hireYear;
        }
        // Методы получения полей
        public string GetSurnameAndInitials()
        {
            return surnameAndInitials;
        }
        public string GetPosition()
        {
            return position;
        }
        public decimal GetSalary()
        {
            return salary;
        }
        public int GetHireYear()
        {
            return hireYear;
        }
        // Метод расчета стажа
        public int GetExperience()
        {
            return DateTime.Now.Year - hireYear;
        }
        // Метод проверки стажа
        public bool HasExperienceMoreThan(int years)
        {
            return GetExperience() > years;
        }
        // Метод отображения данных
        public void ShowInfo()
        {
            Console.WriteLine("Фамилия и инициалы: " + surnameAndInitials);
            Console.WriteLine("Должность: " + position);
            Console.WriteLine("Заработная плата: " + salary);
            Console.WriteLine("Год поступления на работу: " + hireYear);
            Console.WriteLine("Стаж работы: " + GetExperience());
            Console.WriteLine(new string('-', 40));
        }
    }
}