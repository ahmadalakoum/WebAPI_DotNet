using task2.Models;
namespace task2.Repositories;

public interface IDataRepository
{
    IEnumerable<DataItem> GetAll();
}