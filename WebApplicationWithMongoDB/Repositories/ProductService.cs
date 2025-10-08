using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WebApplicationWithMongoDB.Configuration;
using WebApplicationWithMongoDB.Data;
using WebApplicationWithMongoDB.Models;

namespace WebApplicationWithMongoDB.Repositories
{
    public class ProductService: IProductService
    {
        private readonly IMongoCollection<ProductDetails> productCollection;

        public ProductService(IOptions<ProductDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            productCollection = database.GetCollection<ProductDetails>(settings.Value.ProductCollectionName);
        }

        public async Task<List<ProductDetails>> ProductListAsync()
        {
            return await productCollection.Find(_ => true).ToListAsync();
        }
        public async Task<ProductDetails> GetProductDetailByIdAsync(string productId)
        {
            return await productCollection.Find(a => a.Id == productId).FirstOrDefaultAsync();  
        }
        public async Task AddProductAsync(ProductDetails productDetails)
        {
            await productCollection.InsertOneAsync(productDetails);
        }
        public async Task UpdateProductAsync(string productId, ProductDetails productDetails)
        {
            await productCollection.ReplaceOneAsync(a => a.Id == productId, productDetails);
        }
        public async Task DeleteProductAsync(string productId)
        {
            await productCollection.DeleteOneAsync(a => a.Id == productId);
        }
    }
}
