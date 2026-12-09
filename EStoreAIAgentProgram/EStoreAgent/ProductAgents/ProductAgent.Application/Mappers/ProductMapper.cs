using ProductAgent.Domain;
using ProductAgent.Domain.DTOs;

namespace ProductAgent.Application.Mappers
{
        public static class ProductMapper
        {
        //Extension method to map ProductModel to ProductDTO
        public static List<ProductDTO> ToMapProducts(this List<ProductModel> productModels)
            {
                return productModels.Select(product => new ProductDTO(
                    product.Id,
                    product.ProductName,
                    product.ProductDescription,
                    product.BrandName,
                    product.Category,
                    product.ImageName,
                    product.ImageURL,
                    product.Price,
                    product.Quantity
                )).ToList();
            }

        public static ProductDTO ToMapProduct(this ProductModel productModel)
        {
            return new ProductDTO(
              productModel.Id,
              productModel.ProductName,
              productModel.ProductDescription,
              productModel.BrandName,
              productModel.Category,
              productModel.ImageName,
              productModel.ImageURL,
              productModel.Price,
              productModel.Quantity
          );
        }
    }
    }

