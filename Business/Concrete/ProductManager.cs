using System.Collections.Generic;
using Business.Abstract;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.CrossCuttingConcerns.Validation;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using FluentValidation;

namespace Business.Concrete
{
    public class ProductManager: IProductService
    {
        IProductDal _productDal;
        ICategoryService _categoryService;
        

        public ProductManager(IProductDal productDal, ICategoryService categoryService)
        {
            _productDal = productDal;
            _categoryService = categoryService;
        }

        public IDataResult<List<Product>> GetAll()
        {
            //iş kodları
           if (DateTime.Now.Hour == 23)
            {
                return new ErrorDataResult<List<Product>>(Messages.MaintenanceTime);
            }
           return new SuccessDataResult<List<Product>>(_productDal.GetAll(),Messages.ProductsListed);
        }

        public IDataResult<List<Product>> GetAllByCategoryId(int id)
        {
            return new SuccessDataResult<List<Product>>(_productDal.GetAll(p => p.CategoryId == id));
        }

        public IDataResult<List<Product>> GetByUnitPrice(decimal min, decimal max)
        {
            return new SuccessDataResult<List<Product>>
                (_productDal.GetAll(p => p.UnitPrice >= min && p.UnitPrice <= max));
        }

        public IDataResult<List<ProductDetailDto>> GetProductDetails()
        {
            return new SuccessDataResult<List<ProductDetailDto>> (_productDal.GetProductDetails());
        }

        public IDataResult<Product> GetById(int productId)
        {
            return new SuccessDataResult<Product>(_productDal.Get(p => p.ProductId == productId));
        }

        [ValidationAspect(typeof(ProductValidator))]
        public IResult Add(Product product)
        {
            //validation
            //ValidationTool.Validate(new ProductValidator(), product);
            //business codes
            //aynı isimde ürün eklenemez
            //eğer mevcut kategori sayısı 15 i geçtiyse sisteme yeni ürün eklenemez.
            IResult result = BusinessRules.Run(CheckIfProductCountOfCategoryExists(product.ProductName),
                CheckIfProductCountOfCategoryCorrect(product.CategoryId));

            if (result != null)
            {
                return result;
            }
            
            _productDal.Add(product);
            return new SuccessResult(Messages.ProductAdded);
        }

       
        [ValidationAspect(typeof(ProductValidator))]
        public IResult Update(Product product)
        {
            //bir kategoride en fazla on ürün olabilir.
            var result = _productDal.GetAll((P => P.CategoryId == product.CategoryId)).Count;
            if (result >= 10)
            {
                return new ErrorResult(Messages.ProductCountOfCategoryError);
            }
            return new SuccessResult();
        }

        private IResult CheckIfProductCountOfCategoryCorrect(int categoryId)
        {
            //select count (*) from products where categoryıd=1 bu asagıda yazdıgımız kod arkaplanda bunu calıstır.
            var result = _productDal.GetAll((p=>p.CategoryId==categoryId)).Count;
            if (result >= 15)
            {
                return new ErrorResult(Messages.ProductCountOfCategoryError);
            }
            return new SuccessResult();
        }
        private IResult CheckIfProductCountOfCategoryExists(string productName )
        {
            //select count (*) from products where categoryıd=1 bu asagıda yazdıgımız kod arkaplanda bunu calıstır.
            var result = _productDal.GetAll((p=>p.ProductName==productName)).Any();
            if (result)
            {
                return new ErrorResult(Messages.ProductNameAlreadyEXists);
            }
            return new SuccessResult();
        }
    }

    public class BusinessRules
    {
        public static IResult Run(IResult checkIfProductCountOfCategoryExists, IResult checkIfProductCountOfCategoryCorrect)
        {
            throw new NotImplementedException();
        }
    }
 
}