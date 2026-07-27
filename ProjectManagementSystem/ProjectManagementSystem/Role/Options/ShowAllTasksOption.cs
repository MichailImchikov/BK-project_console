using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementSystem.Role.Options
{
    class ShowAllTasksOption : IOption
    {
        public void Execute(Guid CallerOfOptionID)
        {
            Console.WriteLine("All tasks: ");
            var tasks = TaskRepository.Instance.GetAllTasks();
            for(int i = 0; i < tasks.Count; i++)
            {
                string executerName = "The executer was not found";
                if (tasks[i].Executer != Guid.Empty) 
                    executerName = PersonnelRepository.Instance.GetNameByGiud(tasks[i].Executer);

                Console.WriteLine($"{i}. | {tasks[i].Description} | {executerName} | {tasks[i].Status} ");
            }
        }

        public string GetDesctiption()
        {
            return "Show All Tasks";
        }
    }
}
