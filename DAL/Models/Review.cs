using System;

namespace DAL
{
    public class Review
    {
        public int Id { get; set; }

        // קישור לקריאת השירות הספציפית
        public int ServiceRequestId { get; set; }
        public virtual ServiceRequest ServiceRequest { get; set; }

        // קישור לטכנאי שקיבל את הביקורת
        public int TechnicianId { get; set; }
        public virtual Technician Technician { get; set; }

        public int Rating { get; set; } // דירוג 1 עד 5 כוכבים
        public string? Comment { get; set; } // הערה מילולית (אופציונלי)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}