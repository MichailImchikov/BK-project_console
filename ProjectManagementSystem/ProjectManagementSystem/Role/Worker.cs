using ProjectManagementSystem.Role.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementSystem.Role
{
    class Worker : BaseRole
    {
        public Worker(Guid roleID, string name, string login, string password) : base(roleID, name, login, password)
        {
            _options.Add(new ShowTaskByID());
            _options.Add(new ChangeTaskStatus());
        }
    }
}
