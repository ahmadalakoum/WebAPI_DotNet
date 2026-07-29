using task2.Models;
namespace task2.Services;


public interface IDataService
{
    IEnumerable<DataItem> GetAll();
}