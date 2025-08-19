using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDay03ofEFITICourse
{
    internal class Attendance
    {
        public int EmpID { get; set; }
        [Column(TypeName = "Date")]
        public DateTime Date { get; set; }

        public Employee Employee { get; set; }
    }
}
