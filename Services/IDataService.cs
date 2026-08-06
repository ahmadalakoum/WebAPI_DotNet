using task2.Models;
namespace task2.Services;


public interface IDataService
{
    Task<IEnumerable<DataItem>> GetAllAsync();
}