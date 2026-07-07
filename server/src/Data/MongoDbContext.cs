using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class MongoDbContext {
     public IMongoDatabase Database { get; }

     public MongoDbContext(IOptions<MongoDbSettings> settings) {
          var client = new MongoClient(settings.Value.ConnectionString);
          Database = client.GetDatabase(settings.Value.DatabaseName);
     }
}