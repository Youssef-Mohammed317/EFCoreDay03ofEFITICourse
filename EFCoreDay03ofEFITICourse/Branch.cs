using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDay03ofEFITICourse
{
    internal class Branch
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }

        public ICollection<Department> Departments
        { get; set; }
    }
}
