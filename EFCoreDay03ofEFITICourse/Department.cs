using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDay03ofEFITICourse
{
    internal class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public int BranchID { get; set; }
        public Branch Branch { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
