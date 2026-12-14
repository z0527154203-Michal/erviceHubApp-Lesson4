namespace DAL
{
    public class TechnicianService
    {
        public int Id { get; set; }

        // מפתח זר לטכנאי
        public int TechnicianId { get; set; }
        public virtual Technician Technician { get; set; }

        // מפתח זר לקטגוריה / תת-תחום
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        // נתוני התמחור והזמן הספציפיים לשילוב הזה
        public decimal BasePrice { get; set; }
        public int EstimatedMinutes { get; set; }
    }
}