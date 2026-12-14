using System;

namespace DAL
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        // הלקוח שפתח את הקריאה (חובה)
        public int ClientId { get; set; }
        public virtual Client Client { get; set; }

        // תחום התקלה (חובה)
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        // הטכנאי ששובץ (Nullable - כי בהתחלה הקריאה פתוחה ועדיין לא שובץ טכנאי)
        public int? AssignedTechnicianId { get; set; }
        public virtual Technician? AssignedTechnician { get; set; }

        public string ProblemDescription { get; set; }
        public int UrgencyLevel { get; set; } // 1 = גמיש/זול, 2 = רגיל, 3 = דחוף
        public decimal MaxBudget { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public decimal? FinalPrice { get; set; }
        public string Status { get; set; } // למשל: "Open", "Assigned", "Completed"

        // קשר 1:1 לביקורת שתושאר בסיום הטיפול
        public virtual Review? Review { get; set; }
    }
}