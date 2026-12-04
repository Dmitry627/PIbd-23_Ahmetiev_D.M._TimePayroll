using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimePayroll.Data;
using TimePayroll.Entities;

namespace TimePayroll.Repositories.Implementations;

// Хранит проекты в PostgreSQL
public class ProjectRepository : IProjectRepository
{
    private readonly Func<DataContext> _createContext;
    private readonly ILogger<ProjectRepository> _logger;

    public ProjectRepository(Func<DataContext> createContext, ILogger<ProjectRepository> logger)
    {
        _createContext = createContext;
        _logger = logger;
    }

    // Возвращает список проектов
    public IEnumerable<Project> ReadProjects()
    {
        _logger.LogInformation("Чтение списка проектов");
        try {
            using var context = _createContext();
            var projects = context.Projects.AsNoTracking().ToList();
            _logger.LogInformation("Получено проектов: {Count}", projects.Count);
            return projects;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при чтении списка проектов");
            throw;
        }
    }

    // Возвращает проект по идентификатору
    public Project ReadProjectById(long id)
    {
        _logger.LogInformation("Поиск проекта {ProjectId}", id);
        try {
            using var context = _createContext();
            var project = FindProject(context, id);
            _logger.LogInformation("Найден проект {ProjectId}", project.Id);
            return project;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при поиске проекта {ProjectId}", id);
            throw;
        }
    }

    // Добавляет проект
    public void CreateProject(Project project)
    {
        _logger.LogInformation("Добавление проекта {Name}, тип {ProjectType}, менеджер {ManagerId}, разработчик {DeveloperId}",
            project.Name, project.Type, project.ManagerId, project.DeveloperId);
        try {
            using var context = _createContext();
            context.Projects.Add(project);
            context.SaveChanges();
            _logger.LogInformation("Добавлен проект {ProjectId}", project.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при добавлении проекта {Name}", project.Name);
            throw;
        }
    }

    // Обновляет данные существующего проекта
    public void UpdateProject(Project project)
    {
        _logger.LogInformation("Изменение проекта {ProjectId}: {Name}, тип {ProjectType}, менеджер {ManagerId}, разработчик {DeveloperId}",
            project.Id, project.Name, project.Type, project.ManagerId, project.DeveloperId);
        try {
            using var context = _createContext();
            var existing = FindProject(context, project.Id);
            context.Entry(existing).CurrentValues.SetValues(project);
            context.SaveChanges();
            _logger.LogInformation("Обновлён проект {ProjectId}", project.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при изменении проекта {ProjectId}", project.Id);
            throw;
        }
    }

    // Удаляет существующий проект
    public void DeleteProject(Project project)
    {
        _logger.LogInformation("Удаление проекта {ProjectId}", project.Id);
        try {
            using var context = _createContext();
            var existing = FindProject(context, project.Id);
            context.Projects.Remove(existing);
            context.SaveChanges();
            _logger.LogInformation("Удалён проект {ProjectId}", project.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при удалении проекта {ProjectId}", project.Id);
            throw;
        }
    }

    private static Project FindProject(DataContext context, long id) =>
        context.Projects.Find(id)
        ?? throw new InvalidOperationException($"Проект с идентификатором {id} не найден.");
}
