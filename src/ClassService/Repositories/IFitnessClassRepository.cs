using ClassService.Domain;

namespace ClassService.Repositories;

public interface IFitnessClassRepository
{
    Task<List<FitnessClass>> GetAllAsync(string? center, DateTime? from, DateTime? to);
    Task<FitnessClass?> GetByIdAsync(string id);
    Task AddAsync(FitnessClass fitnessClass);
    Task UpdateAsync(FitnessClass fitnessClass);
    Task<bool> DeleteAsync(string id);
}