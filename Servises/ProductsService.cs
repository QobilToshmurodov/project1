using Project1.Models;

namespace Project1.Servises
{
    public class ProductsService
    {
        private readonly ProductsRepository _productRepository;

        public ProductsService(ProductsRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductsModel>> GetAllProducts()
        {
            return await _productRepository.GetAllproducts();
        }

        public async Task<ProductsModel> CreateProduct(ProductsModel model)
        {
            var products = new ProductsModel
            {
                Name = model.Name,
                Price = model.Price,
                CreateDat = model.CreateDat,
            };
            var createdproduct = await _productRepository.CreateProduct(products);
            var result = new ProductsModel()
            {
                Name = createdproduct.Name,
                Price = createdproduct.Price,
                CreateDat = createdproduct.CreateDat,
            };
            return result;
        }

        public async Task<ProductsModel> UpdateProduct(int id, ProductsModel model)
        {
            var products = new ProductsModel
            {
                Name = model.Name,
                Price = model.Price,
                CreateDat = model.CreateDat,
            };
            var updatedProducts = await _productRepository.UpdateProduct(id, products);
            var result = new ProductsModel
            {
                Name = updatedProducts.Name,
                Price = updatedProducts.Price,
                CreateDat = updatedProducts.CreateDat,
            };
            return result;
        }

        public async Task<ProductsModel?> GetProductById(int id)
        {
            return await _productRepository.GetById(id);
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var user = await _productRepository.GetById(id);
            if (user == null)
                return false;

            await _productRepository.DeleteProduct(id);
            return true;
        }
    }
}
