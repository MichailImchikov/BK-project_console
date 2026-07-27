using ProjectManagementSystem.Role.Options;
using System.Text.Json.Serialization;
namespace ProjectManagementSystem.Role
{
    abstract public class BaseRole : IRole
    {
        public Guid RoleId { get; private set; }
        protected readonly List<IOption> _options ;
        public string Name;
        public string Login;
        public string Password;
        public BaseRole(Guid roleId, string name, string login, string password)
        {
            RoleId = roleId;
            _options = new();
            Name = name;
            Login = login;
            Password = password;
        }
        virtual public void Enter()
        {
            while (true)
            {
                PrintOptions();
                ExecuteOption();
            }
        }
        private void ExecuteOption()
        {
            var consoleRead = Console.ReadLine();
            Console.WriteLine();
            if(int.TryParse(consoleRead, out int indexOption) && indexOption < _options.Count)
            {
                _options[indexOption].Execute(RoleId);
            }
        }
        private void PrintOptions()
        {
            Console.WriteLine();
            Console.WriteLine("_____________________________");
            if (_options == null || _options.Count == 0)
            {
                Console.WriteLine("There are no available options");
                return;
            }
            for (int i = 0; i < _options.Count; i++)
            {
                Console.WriteLine(i + ". " + _options[i].GetDesctiption());
            }
            Console.WriteLine("_____________________________");
        }
    }
}
