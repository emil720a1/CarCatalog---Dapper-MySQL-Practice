namespace DefaultNamespace;

public interface ICarRepository
{
    Task<Car> Insert(Car car);

    Task<Car?> Get(string name);

    Task<IEnumerable<Car>> Select();

    Task<Car?> Delete(string name);

    Task<Car?> Update(string name, string newName);

}