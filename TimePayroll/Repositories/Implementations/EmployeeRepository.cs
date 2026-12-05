using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimePayroll.Data;
using TimePayroll.Entities;

namespace TimePayroll.Repositories.Implementations;

// Хранит данные сотрудников в PostgreSQL
public class EmployeeRepository : IEmployeeRepository
{
    private readonly Func<DataContext> _createContext;

    private readonly ILogger<EmployeeRepository> _logger;

    public EmployeeRepository(Func<DataContext> createContext, ILogger<EmployeeRepository> logger)
    {
        _createContext = createContext;
        _logger = logger;
    }

    // Возвращает список сотрудников
    public IEnumerable<Employee> ReadEmployees()
    {
        _logger.LogInformation("Чтение списка сотрудников");
        try {
            using var context = _createContext();
            var employees = context.Employees.AsNoTracking().ToList();
            _logger.LogInformation("Получено работников: {count}", employees.Count);
            return employees;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при чтении списка сотрудников");
            throw;
        }
    }

    // Возвращает сотрудника по идентификатору
    public Employee ReadEmployeeById(long id)
    {
        _logger.LogInformation("Поиск работника {EmployeeId}", id);
        try {
            using var context = _createContext();
            var employee = FindEmployee(context, id);
            _logger.LogInformation("Найден работник {EmployeeId}", employee.Id);
            return employee;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при поиске сотрудника {EmployeeId}", id);
            throw;
        }
    }

    // Добавляет сотрудника
    public void CreateEmployee(Employee employee)
    {
        _logger.LogInformation("Добавление сотрудника {FirstName} {SecondName}",
            employee.FirstName, employee.SecondName);
        try {
            using var context = _createContext();
            context.Employees.Add(employee);
            context.SaveChanges();
            _logger.LogInformation("Успешное добавление сотрудника {FirstName} {SecondName}",
                employee.FirstName, employee.SecondName);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при добавлении сотрудника {FirstName} {SecondName}",
                employee.FirstName, employee.SecondName);
            throw;
        }
    }

    // Обновляет данные сотрудника
    public void UpdateEmployee(Employee employee)
    {
        _logger.LogInformation("Изменение сотрудника {FirstName} {SecondName}",
            employee.FirstName, employee.SecondName);
        try {
            using var context = _createContext();
            var existing = FindEmployee(context, employee.Id);
            context.Entry(existing).CurrentValues.SetValues(employee);
            context.SaveChanges();
            _logger.LogInformation("Обновлен сотрудник {FirstName} {SecondName}",
                employee.FirstName, employee.SecondName);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при изменении сотрудника {FirstName} {SecondName}",
                employee.FirstName, employee.SecondName);
            throw;
        }
    }

    // Удаляет сотрудника по идентификатору
    public void DeleteEmployee(long id)
    {
        _logger.LogInformation("Удаление сотрудника {EmployeeId}", id);
        try {
            using var context = _createContext();
            var existing = FindEmployee(context, id);
            context.Remove(existing);
            context.SaveChanges();
            _logger.LogInformation("Удален сотрудник {EmployeeId}", id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при удалении сотрудника {EmployeeId}", id);
            throw;
        }
    }

    private static Employee FindEmployee(DataContext context, long id) =>
        context.Employees.Find(id)
        ?? throw new InvalidOperationException($"Работник с идентификатором {id} не найден.");
}
