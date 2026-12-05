using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimePayroll.Data;
using TimePayroll.Entities;

namespace TimePayroll.Repositories.Implementations;

// Хранит должности в PostgreSQL
public class PositionRepository : IPositionRepository
{
    private readonly Func<DataContext> _createContext;
    private readonly ILogger<PositionRepository> _logger;

    public PositionRepository(Func<DataContext> createContext, ILogger<PositionRepository> logger)
    {
        _createContext = createContext;
        _logger = logger;
    }

    // Возвращает список должностей
    public IEnumerable<Position> ReadPositions()
    {
        _logger.LogInformation("Чтение списка должностей");
        try {
            using var context = _createContext();
            var positions = context.Positions.AsNoTracking().ToList();
            _logger.LogInformation("Получено должностей: {Count}", positions.Count);
            return positions;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при чтении списка должностей");
            throw;
        }
    }

    // Возвращает должность по идентификатору
    public Position ReadPositionById(int id)
    {
        _logger.LogInformation("Поиск должности {PositionId}", id);
        try {
            using var context = _createContext();
            var position = FindPosition(context, id);
            _logger.LogInformation("Найдена должность {PositionId}", position.Id);
            return position;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при поиске должности {PositionId}", id);
            throw;
        }
    }

    // Добавляет должность
    public void CreatePosition(Position position)
    {
        _logger.LogInformation("Добавление должности {Name} со ставкой {HourlyRate}",
            position.Name, position.HourlyRate);
        try {
            using var context = _createContext();
            context.Positions.Add(position);
            context.SaveChanges();
            _logger.LogInformation("Добавлена должность {PositionId}", position.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при добавлении должности {Name}", position.Name);
            throw;
        }
    }

    // Обновляет название и ставку существующей должности
    public void UpdatePosition(Position position)
    {
        _logger.LogInformation("Изменение должности {PositionId}: {Name}, ставка {HourlyRate}",
            position.Id, position.Name, position.HourlyRate);
        try {
            using var context = _createContext();
            var existing = FindPosition(context, position.Id);
            context.Entry(existing).CurrentValues.SetValues(position);
            context.SaveChanges();
            _logger.LogInformation("Обновлена должность {PositionId}", position.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при изменении должности {PositionId}", position.Id);
            throw;
        }
    }

    // Удаляет существующую должность
    public void DeletePosition(Position position)
    {
        _logger.LogInformation("Удаление должности {PositionId}", position.Id);
        try {
            using var context = _createContext();
            var existing = FindPosition(context, position.Id);
            context.Positions.Remove(existing);
            context.SaveChanges();
            _logger.LogInformation("Удалена должность {PositionId}", position.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при удалении должности {PositionId}", position.Id);
            throw;
        }
    }

    private static Position FindPosition(DataContext context, int id) =>
        context.Positions.Find(id)
        ?? throw new InvalidOperationException($"Должность с идентификатором {id} не найдена.");
}
