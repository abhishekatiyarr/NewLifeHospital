using System.ComponentModel.DataAnnotations;

namespace NewLifeHospital.Models
{
    public class Patient
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string PatientName { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }


        [Required]
        public string BloodGroup { get; set; }


        [Required]
        [Phone]
        public string ContactNumber { get; set; }


        [Required]
        [EmailAddress]
        public string EmailID { get; set; }
    }
}
