using Newtonsoft.Json;
using ProjectManagementSystem.Role;

public class PersonnelRepository
{
    private static readonly Lazy<PersonnelRepository> _instance =
        new Lazy<PersonnelRepository>(() => new PersonnelRepository());

    public static PersonnelRepository Instance => _instance.Value;

    private readonly string _filePath = "roles.json";
    private readonly object _lock = new object(); 

    private PersonnelRepository() { }

    public void CreateJsonWithManager()
    {
        lock (_lock)
        {
            var roles = new List<BaseRole>
            {
                new Manager(Guid.NewGuid(),"Misha","1", "2")
            };

            SaveToFile(roles);
            Console.WriteLine("JSON файл создан. Добавлен 1 Manager.");
        }
    }
    public void AddWorker(BaseRole newWorker)
    {
        lock (_lock)
        {
            var roles = LoadFromFile();
            roles.Add(newWorker);
            SaveToFile(roles);
            Console.WriteLine($"В JSON добавлена новая роль. Всего ролей в файле: {roles.Count}");
        }
    }
    public BaseRole GetRole(string login, string password)
    {
        lock (_lock)
        {
            var roles = LoadFromFile();
            return roles.FirstOrDefault(x => x.Password == password && x.Login == login);
        }
    }
    public Guid? GetGuidByName(string name)
    {
        var roles = LoadFromFile();
        var worker = roles.FirstOrDefault(x => x.Name == name);
        if(worker is null) return null;
        return worker.RoleId;
    }
    public string GetNameByGiud(Guid roleID)
    {
        var roles = LoadFromFile();
        return roles.FirstOrDefault(x => x.RoleId == roleID)?.Name;
    }

    private void SaveToFile(List<BaseRole> roles)
    {
        var settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto,
            Formatting = Newtonsoft.Json.Formatting.Indented
        };

        string json = JsonConvert.SerializeObject(roles, settings);
        File.WriteAllText(_filePath, json);
    }
    private List<BaseRole> LoadFromFile()
    {
        if (!File.Exists(_filePath))
        {
            Console.WriteLine("Файл не найден, создан новый список.");
            return new List<BaseRole>();
        }

        var settings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto
        };

        string json = File.ReadAllText(_filePath);
        return JsonConvert.DeserializeObject<List<BaseRole>>(json, settings) ?? new List<BaseRole>();
    }
}