using DAL;
using System.Collections.Generic;

namespace BL
{
    public class CategoryBL
    {
        public void AddNew(Category c)
        {
            new CategoryDAL().AddNew(c);
        }

        public List<Category> GetAll()
        {
            return new CategoryDAL().GetAll();
        }
    }
}