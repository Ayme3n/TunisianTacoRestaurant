using System.Linq.Expressions;

namespace TequliasRestaurant.Models
{
    public interface IRepository<T> where T: class
    {
        // T houwa type generique
        Task<IEnumerable<T>> GetAllAsync();
        // Gets all records of type T (e.g., all products, all orders).
        Task<IEnumerable<T>> GetAllByIdAsync<TKey>(TKey id, string propertyName, QueryOptions<T> options); // Retrieves all entities that match a given foreign key.

        Task<T> GetByIdAsync(int id, QueryOptions<T> options); // Retrieves a single entity by its primary key.
        Task AddAsync(T entity); // Add a new entity to the database.
        Task UpdateAsync(T entity); // Update an existing entity in the database.
        Task DeleteAsync(int id); // Delete an entity from the database.
    }
}
