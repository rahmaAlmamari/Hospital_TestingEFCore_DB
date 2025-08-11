using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class MedicalRecord
    {
        public int MedicalRecordsID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public string DoctorNotes { get; set; }
        public DateTime Date { get; set; }
    }
}
