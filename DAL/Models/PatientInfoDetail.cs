using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class PatientInfoDetail
    {
        public int ID { get; set; }
        public string PatientName { get; set; } 
        public int Age { get; set; }

        public string Gender { get; set; }

        public string BloodGroup { get; set; }

        public string ContactNumber { get; set; }

        public string EmailID { get; set; }

    }
}
