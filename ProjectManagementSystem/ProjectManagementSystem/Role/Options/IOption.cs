using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementSystem.Role.Options
{
    public interface IOption
    {
        public string GetDesctiption();
        public void Execute(Guid CallerOfOptionID);
    }
}
