using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        public int UserID { get; set; }
        public int StaffID { get; set; }
        public int DepartmentID { get; set; }
        public string DoctorName { get; set; }
        public DateTime DoctorDOB { get; set; }
        public string DoctorGender { get; set; }
        public string DoctorSpecialization { get; set; }
        public string DoctorPhoneNumber { get; set; }
        public string DoctorAddress { get; set; }
        public string DoctorEmail { get; set; }
    }
}
