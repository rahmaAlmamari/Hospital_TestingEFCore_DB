using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class MedicalTreatment
    {
        public int MedicalTreatmentID { get; set; }
        public int MedicalRecordsID { get; set; }
        public string TreatmentPlans { get; set; }
    }
}
