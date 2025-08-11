using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_TestingEFCore_DB.Models
{
    public class MedicalDiagnose
    {
        public int MedicalDiagnoseID { get; set; }
        public int MedicalRecordID { get; set; }
        public string Diagnose { get; set; }
    }
}
