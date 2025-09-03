using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DataBaseFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using NorthwindContext db = new NorthwindContext();
            #region Running raw SQL queries
            #region Select statements
            // var Result = db.Products.FromSqlRaw("Select* from Products where ProductID=1");
            //int ProductId = 1;
            //var Result = db.Products.FromSqlInterpolated($"Select* from Products where ProductID= {ProductId}");
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item.ProductName);
            //}

            #endregion
            #region Update Statement
            //var Result = db.Database.ExecuteSqlRaw("update Products  set ProductName = 'laptop' where ProductID = 1");
            //int ProductId = 1;
            //Result=db.Database.ExecuteSqlInterpolated($"update Products  set ProductName = 'laptop' where ProductID = {ProductId}");
            #endregion
            #endregion

        }
    }
}
