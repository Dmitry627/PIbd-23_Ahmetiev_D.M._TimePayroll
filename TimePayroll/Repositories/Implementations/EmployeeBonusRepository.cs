using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimePayroll.Data;
using TimePayroll.Entities;

namespace TimePayroll.Repositories.Implementations;

// Хранит надбавки сотрудников в PostgreSQL
public class EmployeeBonusRepository : IEmployeeBonusRepository
{
    private readonly Func<DataContext> _createContext;
    private readonly ILogger<EmployeeBonusRepository> _logger;

    public EmployeeBonusRepository(Func<DataContext> createContext, ILogger<EmployeeBonusRepository> logger)
    {
        _createContext = createContext;
        _logger = logger;
    }

    // Возвращает список надбавок
    public IEnumerable<EmployeeBonus> ReadEmployeeBonuses()
    {
        _logger.LogInformation("Чтение списка надбавок");
        try {
            using var context = _createContext();
            var bonuses = context.EmployeeBonuses.AsNoTracking().ToList();
            _logger.LogInformation("Получено надбавок: {Count}", bonuses.Count);
            return bonuses;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при чтении списка надбавок");
            throw;
        }
    }

    // Добавляет надбавку сотрудника
    public void CreateEmployeeBonus(EmployeeBonus bonus)
    {
        _logger.LogInformation("Добавление надбавки сотруднику {EmployeeId}, тип {BonusType}, период {StartDate:d}–{EndDate:d}",
            bonus.EmployeeId, bonus.BonusType, bonus.StartDate, bonus.EndDate);
        try {
            using var context = _createContext();
            context.EmployeeBonuses.Add(bonus);
            context.SaveChanges();
            _logger.LogInformation("Добавлена надбавка {BonusId}", bonus.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при добавлении надбавки сотруднику {EmployeeId}", bonus.EmployeeId);
            throw;
        }
    }

    // Удаляет существующую надбавку
    public void DeleteEmployeeBonus(EmployeeBonus bonus)
    {
        _logger.LogInformation("Удаление надбавки {BonusId}", bonus.Id);
        try {
            using var context = _createContext();
            var existing = context.EmployeeBonuses.Find(bonus.Id)
                ?? throw new InvalidOperationException($"Надбавка с идентификатором {bonus.Id} не найдена.");

            context.EmployeeBonuses.Remove(existing);
            context.SaveChanges();
            _logger.LogInformation("Удалена надбавка {BonusId}", bonus.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при удалении надбавки {BonusId}", bonus.Id);
            throw;
        }
    }
}
