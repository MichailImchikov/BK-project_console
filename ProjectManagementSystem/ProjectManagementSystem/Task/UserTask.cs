
using System.Text.Json.Serialization;

namespace ProjectManagementSystem.Task
{
    public class UserTask
    {
        public Status Status;
        public Guid Executer;
        public string Description { get; private set; }
        public Guid TaskId { get; private set; }
        public UserTask(string description, Guid taskID)
        {
            Status = Status.ToDo;
            TaskId = taskID;
            Description = description;
        }
    }
}
