using task2.Models;
using task2.Repositories;


namespace task2.Services;


public class DataService : IDataService
{

    private readonly IDataRepository _repository;


    public DataService(IDataRepository repository)
    {
        _repository = repository;
    }



    public IEnumerable<DataItem> GetAll()
    {
        return _repository.GetAll();
    }

}