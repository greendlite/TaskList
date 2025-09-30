using TaskList;

TaskController taskController = new TaskController();
taskController.AddTask("Аптека", "Описание");
taskController.AddTask("Работа", "Описание");
taskController.AddTask("Магазин", "Описание");
taskController.AddTask("Больница", "Описание");

while (true)
{
    Console.WriteLine("-------ЗАДАЧИ-------\n");
    Console.WriteLine("1. Список задач");
    Console.WriteLine("2. Создать задачу");
    Console.WriteLine("3. Удалить задачу");
    Console.WriteLine("4. Сохранить в файл .txt");
    Console.WriteLine("5. Список задач сохраненных в файле .txt\n");
    Console.Write("Введите номер:\n>");

    int number = int.Parse(Console.ReadLine());
    Console.WriteLine();

    switch (number)
    {
        case 1:
            {
                taskController.ShowTask();
                Console.WriteLine();

                Console.Write("Введите номер:\n>");
                number = int.Parse(Console.ReadLine());

                taskController.ShowTaskDescription(number);
                Console.WriteLine();
                break;
            }
        case 2:
            {
                Console.Write("Введите название:\n>");
                string name = Console.ReadLine();

                Console.Write("Введите описание:\n>");
                string description = Console.ReadLine();

                taskController.AddTask(name, description);
                Console.WriteLine();
                break;
            }
        case 3:
            {
                Console.Write("Введите название:\n>");
                string name = Console.ReadLine();

                taskController.DeleteTask(name);
                Console.WriteLine();
                break;
            }
        case 4:
            {
                taskController.ShowTask();
                Console.WriteLine();
                Console.Write("Введите номер:\n>");
                number = int.Parse(Console.ReadLine());
                taskController.SaveTaskToFile(number);
                break;
            }
        case 5:
            {
                taskController.ShowTaskToFile();

                Console.Write("Введите номер:\n>");
                number = int.Parse(Console.ReadLine());

                taskController.ReadToSaveFile(number);
                Console.WriteLine();
                break;
            }
        default:
            {
                Console.WriteLine("Такого номера не существует!\n");
                break;
            }
    }
}