

using ProjectManagementSystem.Task;
using System.ComponentModel.Design;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProjectManagementSystem.Role.Options
{
    class ChangeTaskStatus : IOption
    {
        public void Execute(Guid CallerOfOptionID)
        {
            var showTaskById = new ShowTaskByID();
            showTaskById.Execute(CallerOfOptionID);
            var tasks = showTaskById.GetTasksByID(CallerOfOptionID);
            int indexTasks = 0;
            do
            {
                Console.WriteLine();
                Console.WriteLine("Enter the number Taks");
                var console = Console.ReadLine();
                if (!int.TryParse(console, out indexTasks) ) Console.WriteLine("Please write the number");
                else if (indexTasks < 0 || indexTasks >= tasks.Count) Console.WriteLine("Invalid task number");
            } while (indexTasks < 0 || indexTasks >= tasks.Count);

            Console.WriteLine();
            Console.WriteLine(" Status type : ");
            var allStatus = Enum.GetValues<Status>().ToList();
            for(int i =0; i < allStatus.Count;i++)
            {
                Console.WriteLine(value: $"{i}. {allStatus[i].ToString()}");
            }

            int indexStatus = 0;
            do
            {
                Console.WriteLine();
                Console.WriteLine("Enter the number of Status");
                var console = Console.ReadLine();
                if (!int.TryParse(console, out indexStatus)) Console.WriteLine("Please write the number");
                else if (indexStatus < 0 || indexStatus >= allStatus.Count) Console.WriteLine("Invalid status number");
            } while (indexStatus < 0 || indexStatus >= allStatus.Count);
            tasks[indexTasks].Status = allStatus[indexStatus];
            TaskRepository.Instance.SaveTask(tasks[indexTasks]);
        }

        public string GetDesctiption()
        {
            return "Change the Task Status";
        }
    }
}
