using ProjectManagementSystem.Role;

namespace ProjectManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PersonnelRepository.Instance.CreateJsonWithManager();
            //TaskRepository.Instance.SaveTasks(new List<UserTask>());
            BaseRole role = null;
            while(role is null)
            {
                Console.WriteLine("Entry a Login");
                var login = Console.ReadLine();
                Console.WriteLine("Entry a Password");
                var password = Console.ReadLine();
                role = PersonnelRepository.Instance.GetRole(login, password);
            }
            Console.WriteLine("_________Welcome " + role.Name + "_________");
            role.Enter();
        }
    }
}
