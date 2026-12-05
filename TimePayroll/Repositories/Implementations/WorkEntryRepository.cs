using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimePayroll.Data;
using TimePayroll.Entities;

namespace TimePayroll.Repositories.Implementations;

// Хранит записи рабочего времени в PostgreSQL
public class WorkEntryRepository : IWorkEntryRepository
{
    private readonly Func<DataContext> _createContext;
    private readonly ILogger<WorkEntryRepository> _logger;

    public WorkEntryRepository(Func<DataContext> createContext, ILogger<WorkEntryRepository> logger)
    {
        _createContext = createContext;
        _logger = logger;
    }

    // Возвращает список записей рабочего времени
    public IEnumerable<WorkEntry> ReadWorkEntries()
    {
        _logger.LogInformation("Чтение журнала рабочего времени");
        try {
            using var context = _createContext();
            var entries = context.WorkEntries.AsNoTracking().ToList();
            _logger.LogInformation("Получено записей рабочего времени: {Count}", entries.Count);
            return entries;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при чтении журнала рабочего времени");
            throw;
        }
    }

    // Добавляет запись рабочего времени, связывающую сотрудника и проект
    public void CreateWorkEntry(WorkEntry entry)
    {
        _logger.LogInformation("Добавление записи для сотрудника {EmployeeId} по проекту {ProjectId} за {WorkDate:d}, вид работы {WorkType}, часов {Hours}",
            entry.EmployeeId, entry.ProjectId, entry.WorkDate, entry.WorkType, entry.Hours);
        using var context = _createContext();
        using var transaction = context.Database.BeginTransaction();
        try {
            context.WorkEntries.Add(entry);
            context.SaveChanges();
            transaction.Commit();
            _logger.LogInformation("Добавлена запись рабочего времени {WorkEntryId}", entry.Id);
        }
        catch (Exception ex) {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при добавлении записи для сотрудника {EmployeeId} по проекту {ProjectId}",
                entry.EmployeeId, entry.ProjectId);
            throw;
        }
    }

    // Удаляет существующую запись рабочего времени
    public void DeleteWorkEntry(WorkEntry entry)
    {
        _logger.LogInformation("Удаление записи рабочего времени {WorkEntryId}", entry.Id);
        using var context = _createContext();
        using var transaction = context.Database.BeginTransaction();
        try {
            var existing = context.WorkEntries.Find(entry.Id)
                ?? throw new InvalidOperationException($"Запись рабочего времени с идентификатором {entry.Id} не найдена.");

            context.WorkEntries.Remove(existing);
            context.SaveChanges();
            transaction.Commit();
            _logger.LogInformation("Удалена запись рабочего времени {WorkEntryId}", entry.Id);
        }
        catch (Exception ex) {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при удалении записи рабочего времени {WorkEntryId}", entry.Id);
            throw;
        }
    }
}
