using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskList
{
    public class TaskController
    {
        //Список задач
        public List<Task> tasks = new List<Task>();

        //Метод для добавления задачи в List
        public void AddTask(string name, string description)
        {
            foreach (var element in tasks)
            {
                if (name == element.Name)
                {
                    Console.WriteLine($"Задача с именем \"{name}\" уже существует!");
                    return;
                }
            }

            Task task = new Task(name, description);
            tasks.Add(task);
            Console.WriteLine($"Задача \"{name}\" успешно добавлена!");
        }

        //Метод для вывода списка задач
        public void ShowTask()
        {
            int countTasks = tasks.Count;
            if (countTasks == 0)
            {
                Console.WriteLine("Список задач пуст.\n");
                return;
            }

            Console.WriteLine("Список задач:");
            for (int i = 0; i < countTasks; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i].Name}");
            }
        }

        //Метод для удаления задачи по имени
        public void DeleteTask(string name)
        {
            Task? taskToDelete = null; //В C# нельзя удалятьб элементы из списка внутри foreach
            foreach (var element in tasks)
            {
                if (name == element.Name)
                {
                    taskToDelete = element;
                    break;
                }
            }

            if (taskToDelete != null)
            {
                tasks.Remove(taskToDelete);

                Console.WriteLine($"Задача \"{name}\" успешно удалена!");
            }
            else
            {
                Console.WriteLine($"Задачи с именем \"{name}\" не существует!");
            }
        }

        //Метод для вывода описания отдельно взятой задачи
        public void ShowTaskDescription(int number)
        {
            if (IsValidTaskNumber(number))
            {
                int index = number - 1;
                Console.WriteLine(tasks[index].Description);
            }
        }

        //Метод для сохранения отдельно взятой задачи в файл
        public void SaveTaskToFile(int number)
        {
            if (IsValidTaskNumber(number))
            {
                int index = number - 1;

                string folderPath = "C:\\Projects.net\\TaskList\\SavedTasks";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string taskName = tasks[index].Name;
                string taskDescription = tasks[index].Description;
                string fileName = $"{folderPath}/{taskName}.txt";

                try
                {
                    using (StreamWriter sw = new StreamWriter(fileName))
                    {
                        sw.WriteLine($"Название задачи: {taskName}");
                        sw.WriteLine($"Описание задачи: {taskDescription}");
                    }
                    Console.WriteLine($"Задача \"{taskName}\" успешно сохранена в файл!\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при сохранении задачи: {ex.Message}");
                }

            }
        }

        //Метод для проверки на существование задачи
        public bool IsValidTaskNumber(int number)
        {
            int countTasks = tasks.Count;
            int index = number - 1;

            if (index < 0 || index >= countTasks)
            {
                Console.WriteLine($"Задачи под номером \"{number}\" не существует!");
                return false;
            }
            return true;
        }

        //Метод для вывода списка задач сохранненых в файл
        public void ShowTaskToFile()
        {
            //Путь к папке
            string folderPath = "C:\\Projects.net\\TaskList\\SavedTasks";

            //Проверка на существование папки
            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine("Папка не существует!");
                return;
            }

            //Массив файлов
            string[] files = Directory.GetFiles(folderPath);

            //Есть ли в папке файлы
            if (files.Length == 0)
            {
                Console.WriteLine("В папке нет файлов!");
                return;
            }

            //Получить имя файла
            Console.WriteLine("Список задач сохраненных в файл:");
            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Path.GetFileName(files[i])}");
            }
            Console.WriteLine();
        }

        //Метод для чтения отдельно взятой задачи из файла
        public void ReadToSaveFile(int number)
        {
            if (IsValidTaskNumber(number))
            {
                //Индекс
                int index = number - 1;

                //Путь
                string folderPath = "C:\\Projects.net\\TaskList\\SavedTasks";

                //Массив файлов
                string[] files = Directory.GetFiles(folderPath);

                try
                {
                    using (StreamReader sr = new StreamReader(files[index]))
                    {
                        string line = sr.ReadLine();
                        while (line != null)
                        {
                            Console.WriteLine(line);
                            line = sr.ReadLine();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при чтении задачи: {ex.Message}");
                }
            }
        }
    }
}
