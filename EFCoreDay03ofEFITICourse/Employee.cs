using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDay03ofEFITICourse
{
    internal class Employee
    {
        // convention to set id as primary key
        public int ID { get; set; }
        //public int EmployeeID { get; set; }
        [Required]
        public string Name { get; set; }

        public bool IsDeleted { get; set; }

        public int DepartmentID { get; set; } // convention to set this prop as foreign key
        public Department Department { get; set; }

        public ICollection<Attendance> Attendances { get; set; }


    }
}
