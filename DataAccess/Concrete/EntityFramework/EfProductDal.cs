using System.Linq.Expressions;
using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    //NUGET
    public class EfProductDal : EfEntityRepositoryBase<Product,NorthwindContext>, IProductDal
    {
        //.net içerisinde paket olarak geliyor entitiy framwork
        //standart gordugumuz yerde generic hale getiriyoruz

        public List<ProductDetailDto> GetProductDetails()
        {
            using (NorthwindContext context = new NorthwindContext())
            {
                var result = from p in context.Products
                             join c in context.Categories 
                             on p.CategoryId equals c.CategoryId
                              select new ProductDetailDto
                    {
                        ProductID = p.ProductId, ProductName = p.ProductName,
                        CategoryName = c.CategoryName, UnitsInStock = p.UnitsInStock
                    };
                return result.ToList();
            }
            
        }
    }
}