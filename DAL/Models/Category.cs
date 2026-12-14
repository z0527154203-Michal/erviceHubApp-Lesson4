using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // קשר היררכי עצמי: מצביע לקטגוריית האב (null אם זו קטגוריה ראשית)
        public int? ParentCategoryId { get; set; }

        [ForeignKey("ParentCategoryId")]
        public virtual Category? ParentCategory { get; set; }

        // קשרי גומלין (צד ה"רבים")
        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
        public virtual ICollection<TechnicianService> TechnicianServices { get; set; } = new List<TechnicianService>();
        public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}