using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WebApplicationWithMongoDB.Configuration;
using WebApplicationWithMongoDB.Models;

namespace WebApplicationWithMongoDB.Data
{
    public class ProductDbContext
    {
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<ProductDetails> productCollection;

        public ProductDbContext(IOptions<ProductDBSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
            productCollection = _database.GetCollection<ProductDetails>(settings.Value.ProductCollectionName);
        }

        

        
    }
}
