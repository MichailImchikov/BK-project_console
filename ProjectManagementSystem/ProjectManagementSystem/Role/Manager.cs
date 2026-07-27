using ProjectManagementSystem.Role.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementSystem.Role
{
    class Manager : BaseRole
    {
        public Manager(Guid roleID,string name, string login, string password) : base(roleID,name, login, password)
        {
            _options.Add(new CreateNewWorkerOption());
            _options.Add(new CreateNewTaskOption());
            _options.Add(new ShowAllTasksOption());
            _options.Add(new AssignExecuter());
        }
    }
}
