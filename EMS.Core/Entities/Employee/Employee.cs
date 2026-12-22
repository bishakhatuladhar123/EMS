using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.Core.Entities.Employee
{
    public class Employee
    {
        public Guid EmployeeId{get;set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string? Phone { get; set; }
        public string? Position { get; set; }
        public string? Email { get; set; }
        public decimal Salary { get; set; }
    }
}