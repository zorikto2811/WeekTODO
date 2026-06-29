using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.Reflection;

namespace WeekTODO
{
    class Program
    {
        static void Main(string[] args)
        {
            const string FileName = @"C:\Users\zorik\WeekTODO\tasks.json";
            var tasks = new List<ToDoItem>();
            var nextId = 1;
            var counterActive = 0;
            var counterDone = 0;

            static void SaveTasks(List<ToDoItem> tasks)
            {
                var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FileName, json);
            }

            static List<ToDoItem> LoadTasks()
            {
                try
                {
                    var json = File.ReadAllText(FileName);
                    return JsonSerializer.Deserialize<List<ToDoItem>>(json);
                }
                catch
                {
                    return new List<ToDoItem>();
                }
            }
            void AddTask()
            {
                Console.WriteLine("Введите название");
                var title = Console.ReadLine();
                if (title is null)
                {
                    Console.WriteLine("Поле не может быть пустым!");
                    Console.ReadLine();
                }
                else
                {
                    tasks.Add(new ToDoItem { Id = nextId, Title = title });
                    nextId++;
                    Console.WriteLine("Задача добавлена!");
                    counterActive++;
                    SaveTasks(tasks);
                    Console.ReadLine();
                }
            }
            void ShowTask()
            {
                if (tasks.Count == 0) Console.WriteLine("Задач пока нет");
                else
                {
                    foreach (var task in tasks)
                    {
                        if (task.IsDone)
                            Console.WriteLine($"[x] {task.Id}. {task.Title}");
                        else Console.WriteLine($"[ ] {task.Id}. {task.Title}");
                    }
                }
                Console.ReadLine();
            }
            void MarkDone()
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("Задач нет вообще!");
                    Console.ReadLine();
                    return;
                }
                var activeTasks = tasks.Where(t => t.IsDone == false);
                if (counterActive == 0)
                {
                    Console.WriteLine("Задач нет активных!");
                    Console.ReadLine();
                    return;
                }
                foreach (var activeTask in activeTasks)
                {
                    Console.WriteLine(activeTask.Id + ". " + activeTask.Title);
                }
                Console.WriteLine("Выберите что нужно отметить:");

                if (int.TryParse(Console.ReadLine(), out var markedId))
                {
                    var task = activeTasks.FirstOrDefault(t => t.Id == markedId);
                    if (task == null)
                    {
                        Console.WriteLine("Задача не найдена!");
                    }
                    else
                    {
                        task.IsDone = true;
                        Console.WriteLine("Задача выполнена!");
                        counterActive--;
                        counterDone++;
                        SaveTasks(tasks);
                    }
                }
                else
                {
                    Console.WriteLine("Нужно ввести номер");
                    MarkDone();
                }
                Console.ReadLine();
            }
            void DeleteTask()
            {
                foreach (var task in tasks)
                {
                    Console.WriteLine(task.Id + ". " + task.Title);
                }
                Console.WriteLine("Введите номер задачи на удаление");
                try
                {
                    var id = Convert.ToInt32(Console.ReadLine());
                    if (tasks.Remove(tasks.FirstOrDefault(t => t.Id == id)))
                    {
                        Console.WriteLine("Задача удалена!");
                        SaveTasks(tasks);
                    }
                    else Console.WriteLine("Нет такой задачи");
                }
                catch
                {
                    Console.WriteLine("Нет такой задачи!");
                    DeleteTask();
                }
                Console.ReadLine();
            }
            void ShowActive()
            {
                if (tasks.Count == 0) Console.WriteLine("Задач нет вообще!");
                var activeTasks = tasks.Where(t => t.IsDone == false);
                if (activeTasks.ToList().Count == 0) Console.WriteLine("Нет активных задач!");
                foreach (var activeTask in activeTasks)
                {
                    Console.WriteLine($"{activeTask.Id}. {activeTask.Title}");
                }
                Console.ReadLine();
            }
            void ShowStatistics()
            {
                Console.WriteLine($"Всего задач: {tasks.Count}" +
                    $"\nВыполнено: {tasks.Where(t => t.IsDone).ToList().Count}" +
                    $"\nАктивных: {tasks.Where(t => !t.IsDone).ToList().Count}");
                Console.ReadLine();
            }
            void SearchTask()
            {
                Console.WriteLine("Введите название задачи: ");
                var searchItem = Console.ReadLine();
                Console.Clear();
                var foundList = tasks.Where(t => t.Title.Contains(searchItem, StringComparison.CurrentCultureIgnoreCase));
                foreach (var found in foundList)
                {
                    Console.WriteLine(found.Title);
                }
                Console.ReadLine();
            }
            while (true)
            {
                tasks = LoadTasks();
                nextId = tasks.Count + 1;
                var doneTasks = tasks.Where(t => t.IsDone);
                counterDone = doneTasks.ToList().Count;
                counterActive = tasks.Count - counterDone;
                Console.WriteLine($"Активные задачи: {counterActive}, Выполненные: {counterDone}");
                Console.WriteLine("=== Менеджер задач ===" +
                    "\n1. Показать задачи" +
                    "\n2. Добавить задачу" +
                    "\n3. Отметить выполненной" +
                    "\n4. Удалить задачу" +
                    "\n5. Показать активные задачи" +
                    "\n6. Показать статистику" +
                    "\n7. Искать задачу" +
                    "\n0. Выход" +
                    "\nВыберите пункт:");
                var choice = Console.ReadLine();
                if (choice == "0") break;
                else
                {
                    Console.Clear();
                    switch (choice)
                    {
                        case "2":
                            AddTask();
                            break;
                        case "1":
                            ShowTask();
                            break;
                        case "3":
                            MarkDone();
                            break;
                        case "4":
                            DeleteTask();
                            break;
                        case "5":
                            ShowActive();
                            break;
                        case "6":
                            ShowStatistics();
                            break;
                        case "7":
                            SearchTask();
                                break;
                        default:
                            Console.WriteLine("Не то пальто!");
                            break;
                    }
                    Console.Clear();
                }
            }
        }
    }
}
