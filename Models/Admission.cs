using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class Admission
    {
        public int AdmissionID { get; set; }
        public int PatientID { get; set; }
        public int RoomNumber { get; set; }
        public int ReceptionistID { get; set; }
        public DateTime DateIn { get; set; }
        public DateTime? DateOut { get; set; } // Nullable in case the patient is still admitted
    }
}
