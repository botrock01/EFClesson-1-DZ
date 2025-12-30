using EFClesson_1_DZ;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EFClesson_1_DZ
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }


        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }


        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }

    public class ToDoContext : DbContext
    {
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Category> Categories { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite("Data Source=todo.db");
        }
    }
    public class CategoryService
    {
        private readonly ToDoContext _context;


        public CategoryService(ToDoContext context)
        {
            _context = context;
        }


        public void Add(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }


        public void Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }


        public void Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }


        public List<Category> GetAll()
        {
            return _context.Categories.ToList();
        }


        public Category GetById(int id)
        {
            return _context.Categories.Find(id);
        }
    }
    public class TaskService
    {
        private readonly ToDoContext _context;


        public TaskService(ToDoContext context)
        {
            _context = context;
        }


        public void Add(TaskItem task)
        {
            _context.Tasks.Add(task);
            _context.SaveChanges();
        }


        public void Update(TaskItem task)
        {
            _context.Tasks.Update(task);
            _context.SaveChanges();
        }


        public void Delete(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }
        }


        public List<TaskItem> GetAll()
        {
            return _context.Tasks.Include(t => t.Category).ToList();
        }


        public TaskItem GetById(int id)
        {
            return _context.Tasks.Include(t => t.Category)
            .FirstOrDefault(t => t.Id == id);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new ToDoContext())
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();


                var categoryService = new CategoryService(context);
                var taskService = new TaskService(context);

                var work = new Category { Name = "Робота", Description = "Робочі задачі" };
                var home = new Category { Name = "Дім", Description = "Домашні справи" };


                categoryService.Add(work);
                categoryService.Add(home);


                taskService.Add(new TaskItem
                {
                    Title = "Зробити звіт",
                    Description = "Фінансовий звіт за місяць",
                    Status = "Нове",
                    CreatedAt = DateTime.Now,
                    CategoryId = work.Id
                });


                taskService.Add(new TaskItem
                {
                    Title = "Прибрати кімнату",
                    Description = "Генеральне прибирання",
                    Status = "В процесі",
                    CreatedAt = DateTime.Now,
                    CategoryId = home.Id
                });

                Console.WriteLine("Категорії:");
                foreach (var c in categoryService.GetAll())
                    Console.WriteLine($"{c.Id}: {c.Name}");


                Console.WriteLine("\nЗадачі:");
                foreach (var t in taskService.GetAll())
                    Console.WriteLine($"{t.Id}: {t.Title} [{t.Status}] ({t.Category.Name})");


                var taskToUpdate = taskService.GetById(1);
                taskToUpdate.Status = "Виконано";
                taskService.Update(taskToUpdate);


                Console.WriteLine("\nПісля оновлення:");
                Console.WriteLine(taskService.GetById(1).Status);


                taskService.Delete(2);


                Console.WriteLine("\nПісля видалення однієї задачі:");
                Console.WriteLine($"К-сть задач: {taskService.GetAll().Count}");
            }
        }
    }
}
