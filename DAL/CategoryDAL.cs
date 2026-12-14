using System;
using System.Collections.Generic;
using System.Linq;

namespace DAL
{
    public class CategoryDAL
    {
        public void AddNew(Category c)
        {
            using ServiceHubContext ctx = new();
            ctx.Categories.Add(c);
            ctx.SaveChanges();
        }

        public List<Category> GetAll()
        {
            try
            {
                using ServiceHubContext ctx = new();
                List<Category> l = ctx.Categories.ToList();
                return l;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                return null;
            }
        }
    }
}