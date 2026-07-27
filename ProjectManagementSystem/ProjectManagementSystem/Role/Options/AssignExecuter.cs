using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectManagementSystem.Role.Options
{
    class AssignExecuter : IOption
    {
        public void Execute(Guid CallerOfOptionID)
        {
            new ShowAllTasksOption().Execute(CallerOfOptionID);
            var tasks = TaskRepository.Instance.GetAllTasks();
            int indexTask = 0;
            do
            {
                Console.WriteLine("Enter a number Task");
                var consoleEnter = Console.ReadLine();
                if (int.TryParse(consoleEnter, out indexTask))
                {
                    if ((indexTask >= tasks.Count || indexTask < 0)) Console.WriteLine("Invalid issue number!!!");
                }
                else Console.WriteLine("It's not a number.");
            } while (indexTask >= tasks.Count || indexTask < 0);

            Console.WriteLine("Enter the Name Executer");
            var nameExecuter = Console.ReadLine();
            Guid? idExecuter;
            do
            {
                idExecuter = PersonnelRepository.Instance.GetGuidByName(nameExecuter);
                if (!idExecuter.HasValue) Console.WriteLine("Executer not find");

            } while (!idExecuter.HasValue);
            if (idExecuter.HasValue) tasks[indexTask].Executer = idExecuter.Value;
            TaskRepository.Instance.SaveTasks(tasks);
            Console.WriteLine("The executer has been successfully assigned");
        }

        public string GetDesctiption()
        {
            return "Assign a Executer";
        }
    }
}
