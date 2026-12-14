using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace DAL
{
    public class Technician
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        [MaxLength(15)]
        public string Phone { get; set; }

        public string City { get; set; }
        public int YearsOfExperience { get; set; }
        public decimal OutOfCityFee { get; set; }
        public decimal UrgentFee { get; set; }
        public DateTime NextAvailableDate { get; set; }

        // קשרי גומלין (צד ה"רבים")
        public virtual ICollection<TechnicianService> TechnicianServices { get; set; } = new List<TechnicianService>();
        public virtual ICollection<ServiceRequest> AssignedRequests { get; set; } = new List<ServiceRequest>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}