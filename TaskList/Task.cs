using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskList
{
    public class Task
    {
        public string Name { get; set; }
        public string Description { get; set; }

        //Конструктор с двумя переменными
        public Task(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
