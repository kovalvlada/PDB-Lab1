using System;
using System.Collections.Generic;

namespace OopDemoApp
{
    // -------------------------------------------------------------------
    // 1. АБСТРАКТНИЙ КЛАС
    // -------------------------------------------------------------------
    public abstract class Employee
    {
        // Публічні властивості простих типів
        public string Name { get; set; }
        public int ExperienceYears { get; set; }

        // Приватне поле та відповідна властивість із валідацією
        private decimal _baseSalary;
        public decimal BaseSalary
        {
            get => _baseSalary;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Базова зарплата не може бути від'ємною!");
                _baseSalary = value;
            }
        }

        // Конструктор
        protected Employee(string name, int experienceYears, decimal baseSalary)
        {
            Name = name;
            ExperienceYears = experienceYears;
            BaseSalary = baseSalary;
        }

        // Абстрактний метод (повинен бути реалізований у похідних класах)
        public abstract decimal CalculateMonthlyPay();

        // Віртуальний метод для опису працівника
        public virtual string GetInfo()
        {
            return $"Працівник: {Name}, Досвід: {ExperienceYears} р., Ставка: {BaseSalary:C}";
        }
    }

    // -------------------------------------------------------------------
    // 2. ПОХІДНИЙ КЛАС (Успадкування)
    // -------------------------------------------------------------------
    public class Developer : Employee
    {
        // Властивість: список простих типів (мова програмування / навички)
        public List<string> ProgrammingLanguages { get; set; }

        // Приватне поле для підрахунку виконаних тасків
        private int _completedTasksCount;

        // Конструктор
        public Developer(string name, int experienceYears, decimal baseSalary, List<string> languages)
            : base(name, experienceYears, baseSalary)
        {
            ProgrammingLanguages = languages ?? new List<string>();
            _completedTasksCount = 0;
        }

        // Приватний допоміжний метод
        private decimal GetPerformanceBonus()
        {
            return _completedTasksCount * 50m; // 50 у.о. за кожне виконане завдання
        }

        // Публічні перевантажені методи (Method Overloading)
        public void CompleteTask()
        {
            _completedTasksCount++;
            Console.WriteLine($"[Dev Log] {Name} виконав завдання. Всього виконано: {_completedTasksCount}");
        }

        public void CompleteTask(int taskCount)
        {
            if (taskCount > 0)
            {
                _completedTasksCount += taskCount;
                Console.WriteLine($"[Dev Log] {Name} виконав {taskCount} завдань за раз. Всього: {_completedTasksCount}");
            }
        }

        // Реалізація абстрактного методу
        public override decimal CalculateMonthlyPay()
        {
            return BaseSalary + GetPerformanceBonus();
        }

        // Перевизначення віртуального методу (Polymorphism)
        public override string GetInfo()
        {
            string langs = string.Join(", ", ProgrammingLanguages);
            return $"{base.GetInfo()} | Роль: Developer | Мови: [{langs}] | Виконано тасків: {_completedTasksCount}";
        }
    }

    // -------------------------------------------------------------------
    // 3. ДОПОМІЖНИЙ КЛАС ДЛЯ ЗВ'ЯЗКІВ (Проєкт)
    // -------------------------------------------------------------------
    public class Project
    {
        public string Title { get; set; }
        public decimal Budget { get; set; }

        public Project(string title, decimal budget)
        {
            Title = title;
            Budget = budget;
        }

        public string GetProjectDetails()
        {
            return $"Проєкт: \"{Title}\" з бюджетом {Budget:C}";
        }
    }

    // -------------------------------------------------------------------
    // 4. КЛАС, ЩО МІСТИТЬ ПОСИЛАННЯ ТА СПИСОК ОБ'ЄКТІВ
    // -------------------------------------------------------------------
    public class Manager : Employee
    {
        // Властивість: посилання на інший об'єкт (Project)
        public Project ManagedProject { get; set; }

        // Властивість: список об'єктів (команда розробників)
        public List<Developer> Team { get; set; }

        // Конструктор
        public Manager(string name, int experienceYears, decimal baseSalary, Project project)
            : base(name, experienceYears, baseSalary)
        {
            ManagedProject = project;
            Team = new List<Developer>();
        }

        // Публічні методи для роботи зі списком об'єктів
        public void AddTeamMember(Developer developer)
        {
            if (developer != null)
            {
                Team.Add(developer);
                Console.WriteLine($"Менеджер {Name} додав розробника {developer.Name} до проєкту \"{ManagedProject?.Title}\".");
            }
        }

        // Перевантажений метод (Method Overloading)
        public void AssignBonus(decimal fixedAmount)
        {
            Console.WriteLine($"[Manager Log] Менеджер {Name} виписав собі фіксовану премію: {fixedAmount:C}");
            BaseSalary += fixedAmount;
        }

        public void AssignBonus(double percentageMultiplier)
        {
            decimal bonus = BaseSalary * (decimal)percentageMultiplier;
            Console.WriteLine($"[Manager Log] Менеджер {Name} отримав відсоткову премію ({percentageMultiplier * 100}%): {bonus:C}");
            BaseSalary += bonus;
        }

        // Реалізація абстрактного методу
        public override decimal CalculateMonthlyPay()
        {
            // Зарплата менеджера залежить від розміру команди
            decimal teamBonus = Team.Count * 200m;
            return BaseSalary + teamBonus;
        }

        public override string GetInfo()
        {
            string projectInfo = ManagedProject != null ? ManagedProject.Title : "Без проєкту";
            return $"{base.GetInfo()} | Роль: Manager | Проєкт: \"{projectInfo}\" | Членів команди: {Team.Count}";
        }
    }

    // -------------------------------------------------------------------
    // 5. ТОЧКА ВХОДУ (Демонстрація всіх можливостей)
    // -------------------------------------------------------------------
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ДЕМОНСТРАЦІЯ КОНЦЕПЦІЙ ООП ===\n");

            // 1. Створення об'єкта класу Project (посилання на об'єкт)
            Project mainProject = new Project("ERP System Modernization", 150000m);
            Console.WriteLine(mainProject.GetProjectDetails());
            Console.WriteLine(new string('-', 50));

            // 2. Створення об'єктів класу Developer (прості типи, списки простих типів)
            Developer dev1 = new Developer("Олексій", 3, 3000m, new List<string> { "C#", "SQL", "TypeScript" });
            Developer dev2 = new Developer("Марія", 5, 4500m, new List<string> { "Python", "Docker", "Go" });

            // 3. Створення об'єкта класу Manager (посилання на Project)
            Manager manager = new Manager("Iрина", 7, 5000m, mainProject);

            // 4. Заповнення властивості-списку об'єктів (команда менеджера)
            manager.AddTeamMember(dev1);
            manager.AddTeamMember(dev2);
            Console.WriteLine(new string('-', 50));

            // 5. Виклик перевантажених методів класу Developer
            dev1.CompleteTask();           // Перша версія (без аргументів)
            dev1.CompleteTask(3);          // Друга версія (із параметром count)
            dev2.CompleteTask(5);
            Console.WriteLine(new string('-', 50));

            // 6. Виклик перевантажених методів класу Manager
            manager.AssignBonus(500m);     // Перевантаження з фіксованою сумою (decimal)
            manager.AssignBonus(0.10);     // Перевантаження з відсотком (double)
            Console.WriteLine(new string('-', 50));

            // 7. Поліморфічна обробка (список абстрактного типу Employee)
            List<Employee> companyEmployees = new List<Employee>
            {
                dev1,
                dev2,
                manager
            };

            Console.WriteLine("\n=== ЗВІТ ПО СПІВРОБІТНИКАХ (ПОЛІМОРФІЗМ) ===");
            foreach (Employee emp in companyEmployees)
            {
                // Виклик перевизначених методів GetInfo() та CalculateMonthlyPay()
                Console.WriteLine(emp.GetInfo());
                Console.WriteLine($"Підсумкова виплата за місяць: {emp.CalculateMonthlyPay():C}");
                Console.WriteLine();
            }
        }
    }
}