using ClassService.Domain;
using MongoDB.Driver;

namespace ClassService.Repositories;

public class FitnessClassRepository : IFitnessClassRepository
{
    private readonly IMongoCollection<FitnessClass> _collection;

    public FitnessClassRepository(IConfiguration configuration)
    {
        var connectionString = configuration["MONGODB_CONNECTION_STRING"]
            ?? throw new InvalidOperationException("MONGODB_CONNECTION_STRING mangler");
        var databaseName = configuration["MONGODB_DATABASE"]
            ?? throw new InvalidOperationException("MONGODB_DATABASE mangler");

        var client = new MongoClient(connectionString);
        var database = client.GetDatabase(databaseName);
        _collection = database.GetCollection<FitnessClass>("classes");
    }

    public async Task<List<FitnessClass>> GetAllAsync(string? center, DateTime? from, DateTime? to)
    {
        var filter = Builders<FitnessClass>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(center))
            filter &= Builders<FitnessClass>.Filter.Eq(c => c.Center, center);
        if (from.HasValue)
            filter &= Builders<FitnessClass>.Filter.Gte(c => c.TimeSlot.Start, from.Value);
        if (to.HasValue)
            filter &= Builders<FitnessClass>.Filter.Lte(c => c.TimeSlot.Start, to.Value);

        return await _collection.Find(filter).SortBy(c => c.TimeSlot.Start).ToListAsync();
    }

    public async Task<FitnessClass?> GetByIdAsync(string id)
        => await _collection.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task AddAsync(FitnessClass fitnessClass)
        => await _collection.InsertOneAsync(fitnessClass);

    public async Task UpdateAsync(FitnessClass fitnessClass)
        => await _collection.ReplaceOneAsync(c => c.Id == fitnessClass.Id, fitnessClass);

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(c => c.Id == id);
        return result.DeletedCount > 0;
    }
}