using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirCanada.eHR.Onboarding.Client.Helpers
{
    public class TaskData
    {
        public TaskData(string name, bool isCompleted = false)
        {
            Name = name;
            IsCompleted = isCompleted;
        }

        public string Name { get; set; }
        public bool IsCompleted { get; set; }
    }

}
