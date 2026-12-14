using System.Collections.Generic;

namespace DAL
{
    public class Client
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Address { get; set; }

        public string? Email { get; set; }
        // לכל לקוח יכולות להיות מספר קריאות שירות
        public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}