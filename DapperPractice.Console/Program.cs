
using System.Globalization;
using DapperPractice.Console;
using DefaultNamespace;
using MySqlConnector;

System.Console.Write("Назва бази MySQL: ");
string? database = System.Console.ReadLine()?.Trim();

if (string.IsNullOrWhiteSpace(database))
{
    System.Console.WriteLine("Назва бази не може бути порожньою.");
    return;
}

System.Console.Write("Користувач MySQL [root]: ");
string? user = System.Console.ReadLine()?.Trim();
if (string.IsNullOrWhiteSpace(user)) user = "root";

System.Console.Write("Пароль MySQL: ");
string? password = System.Console.ReadLine();
if (password is null) return;

var settings = new MySqlConnectionStringBuilder
{
    Server = "localhost",
    Port = 3306,
    UserID = user,
    Password = password,
    Database = database
};

var repository = new CarRepository(settings.ConnectionString);

while (true)
{
    System.Console.WriteLine("\n1. Показати автомобілі");
    System.Console.WriteLine("2. Знайти автомобіль за назвою");
    System.Console.WriteLine("3. Додати автомобіль");
    System.Console.WriteLine("4. Змінити назву автомобіля");
    System.Console.WriteLine("5. Видалити автомобіль");
    System.Console.WriteLine("0. Вийти");
    System.Console.Write("Обери дію: ");
    string? choice = System.Console.ReadLine()?.Trim();

    if (choice is null or "0") break;

    try
    {
        switch (choice)
        {
            case "1":
                var cars = (await repository.Select()).ToList();
                if (cars.Count == 0) System.Console.WriteLine("Автомобілів не знайдено.");
                foreach (Car car in cars) System.Console.WriteLine($"ID: {car.Id} | {car}");
                break;

            case "2":
                string? searchName = ReadName("Назва автомобіля: ");
                if (searchName is null) break;
                Car? found = await repository.Get(searchName);
                System.Console.WriteLine(found is null ? "Автомобіль не знайдено." : $"ID: {found.Id} | {found}");
                break;

            case "3":
                string? newName = ReadName("Назва нового автомобіля: ");
                if (newName is null) break;
                System.Console.Write("Максимальна швидкість (км/год): ");
                string? speedText = System.Console.ReadLine()?.Trim();
                if ((!double.TryParse(speedText, NumberStyles.Float, CultureInfo.CurrentCulture, out double speed) &&
                     !double.TryParse(speedText, NumberStyles.Float, CultureInfo.InvariantCulture, out speed)) ||
                    !double.IsFinite(speed) || speed < 0)
                {
                    System.Console.WriteLine("Введи коректне невід’ємне число.");
                    break;
                }
                Car created = await repository.Insert(new Car { Name = newName, MaxSpeed = speed });
                System.Console.WriteLine($"Додано: ID {created.Id} | {created}");
                break;

            case "4":
                string? oldName = ReadName("Поточна назва: ");
                if (oldName is null) break;
                string? replacementName = ReadName("Нова назва: ");
                if (replacementName is null) break;
                Car? updated = await repository.Update(oldName, replacementName);
                System.Console.WriteLine(updated is null ? "Автомобіль не знайдено." : $"Оновлено: ID {updated.Id} | {updated}");
                break;

            case "5":
                string? deleteName = ReadName("Назва автомобіля для видалення: ");
                if (deleteName is null) break;
                Car? deleted = await repository.Delete(deleteName);
                System.Console.WriteLine(deleted is null ? "Автомобіль не знайдено." : $"Видалено: ID {deleted.Id} | {deleted}");
                break;

            default:
                System.Console.WriteLine("Невідома дія. Обери пункт від 0 до 5.");
                break;
        }
    }
    catch (MySqlException error)
    {
        System.Console.WriteLine($"Помилка роботи з MySQL: {error.Message}");
    }
}

static string? ReadName(string prompt)
{
    System.Console.Write(prompt);
    string? value = System.Console.ReadLine()?.Trim();
    if (!string.IsNullOrWhiteSpace(value)) return value;
    System.Console.WriteLine("Назва не може бути порожньою.");
    return null;
}
