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



    public async Task<IEnumerable<DataItem>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

}