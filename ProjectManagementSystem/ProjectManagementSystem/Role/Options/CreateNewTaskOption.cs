
using ProjectManagementSystem.Task;

namespace ProjectManagementSystem.Role.Options
{
    class CreateNewTaskOption : IOption
    {
        public void Execute(Guid CallerOfOptionID)
        {
            var description = GetStringConsole("description");
            var newTask = new UserTask(description, Guid.NewGuid());
            var nameExecuter = GetStringConsole("executer name");
            var idExecuter = PersonnelRepository.Instance.GetGuidByName(nameExecuter);
            if (idExecuter.HasValue) newTask.Executer = idExecuter.Value;
            else Console.WriteLine("Executer not find");

            TaskRepository.Instance.AddNewTaks(newTask);
            new ShowAllTasksOption().Execute(CallerOfOptionID);
        }
        private string GetStringConsole(string writtenText)
        {
            Console.WriteLine("Enter a "+ writtenText);
            return Console.ReadLine();
        }
        public string GetDesctiption()
        {
            return "Create a new Task";
        }
    }
}
