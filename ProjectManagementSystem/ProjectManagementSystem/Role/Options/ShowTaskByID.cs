using ProjectManagementSystem.Task;

namespace ProjectManagementSystem.Role.Options
{
    class ShowTaskByID : IOption
    {
        public void Execute(Guid CallerOfOptionID)
        {
            Console.WriteLine($"{PersonnelRepository.Instance.GetNameByGiud(CallerOfOptionID)} Tasks:");
            var tasksByID = GetTasksByID(CallerOfOptionID);
            for (int i = 0; i < tasksByID.Count; i++)
            {
                string executerName = "The executer was not found";
                if (tasksByID[i].Executer != Guid.Empty)
                    executerName = PersonnelRepository.Instance.GetNameByGiud(tasksByID[i].Executer);

                Console.WriteLine($"{i}. {tasksByID[i].Description} {executerName} {tasksByID[i].Status} ");
            }
        }
        public List<UserTask> GetTasksByID(Guid CallerOfOptionID)
        {
            var tasks = TaskRepository.Instance.GetAllTasks();
            return tasks.Where(x => x.Executer == CallerOfOptionID).ToList();
        }
        public string GetDesctiption()
        {
            return "Show my Tasks";
        }
    }
}
