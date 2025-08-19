using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDay03ofEFITICourse
{
    internal class Project
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public Department Department { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}
