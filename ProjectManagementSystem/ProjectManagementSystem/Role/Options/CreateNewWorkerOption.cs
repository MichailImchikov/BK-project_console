
namespace ProjectManagementSystem.Role.Options
{
    class CreateNewWorkerOption : IOption
    {
        public void Execute(Guid CallerOfOptionID)
        {
            string name = GetStringConsole("Enter a name");
            string login = GetStringConsole("Enter a login");
            string password = GetStringConsole("Enter a Password");

            var newWorker = new Worker(Guid.NewGuid(),name, login, password);
            PersonnelRepository.Instance.AddWorker(newWorker);
        }
        private string GetStringConsole(string writtenText)
        {
            Console.WriteLine(writtenText);
            return Console.ReadLine();
        }
        public string GetDesctiption()
        {
            return "Add a new employee";
        }
    }
}
