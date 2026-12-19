using TimePayroll.Builders;
using Microsoft.Extensions.Logging;
using TimePayroll.Repositories;

namespace TimePayroll.Reports;

// Формирует Word-отчет по выбранным справочникам
public class WordReferenceReport
{
    // Предоставляет список должностей
    private readonly IPositionRepository _positionRepository;

    // Предоставляет список работников
    private readonly IEmployeeRepository _employeeRepository;

    // Предоставляет список проектов
    private readonly IProjectRepository _projectRepository;

    // Записывает сведения о создании отчета
    private readonly ILogger<WordReferenceReport> _logger;

    // Принимает репозитории и логгер отчета
    public WordReferenceReport(IPositionRepository positionRepository, IEmployeeRepository employeeRepository, IProjectRepository projectRepository, ILogger<WordReferenceReport> logger)
    {
        _positionRepository = positionRepository
            ?? throw new ArgumentNullException(nameof(positionRepository));

        _employeeRepository = employeeRepository
            ?? throw new ArgumentNullException(nameof(employeeRepository));

        _projectRepository = projectRepository
            ?? throw new ArgumentNullException(nameof(projectRepository));

        _logger = logger
            ?? throw new ArgumentNullException(nameof(logger));
    }

    // Создает документ с выбранными справочниками
    public bool CreateDoc(string filePath, bool includePositions, bool includeEmployees, bool includeProjects)
    {
        try {
            _logger.LogInformation(
                "Создание Word-отчета {FilePath}, должности {Positions}, работники {Employees}, проекты {Projects}",
                filePath, includePositions, includeEmployees, includeProjects);

            if (!includePositions && !includeEmployees && !includeProjects)
                throw new ArgumentException("Выберите хотя бы один справочник");

            var builder = new WordBuilder(filePath)
                .AddHeader("Отчет по справочникам");

            if (includePositions) {
                builder.AddHeader("Должности")
                    .AddTable(new[] { 800, 3000, 2000 }, GetPositions());
            }

            if (includeEmployees) {
                builder.AddHeader("Работники")
                    .AddTable(new[] { 800, 2000, 2000, 1600 }, GetEmployees());
            }

            if (includeProjects) {
                builder.AddHeader("Проекты")
                    .AddTable(new[] { 800, 2400, 1000, 1400, 1400 }, GetProjects());
            }

            builder.Build();
            _logger.LogInformation("Word-отчет сохранен в {FilePath}", filePath);
            return true;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при создании Word-отчета {FilePath}", filePath);
            return false;
        }
    }

    // Подготавливает строки таблицы должностей
    private List<string[]> GetPositions()
    {
        var rows = new List<string[]>
        {
            new[] { "ID", "Должность", "Почасовая ставка" }
        };

        var positions = _positionRepository.ReadPositions();

        rows.AddRange(
            positions.Select(position => new[]
            {
                position.Id.ToString(),
                position.Name,
                position.HourlyRate.ToString("F2")
            })
        );

        return rows;
    }

    // Подготавливает строки таблицы работников
    private List<string[]> GetEmployees()
    {
        var rows = new List<string[]>
        {
            new[] { "ID", "Имя", "Фамилия", "ID должности" }
        };

        var employees = _employeeRepository.ReadEmployees();

        rows.AddRange(
            employees.Select(employee => new[]
            {
                employee.Id.ToString(),
                employee.FirstName,
                employee.SecondName,
                employee.PositionId.ToString()
            })
        );

        return rows;
    }

    // Подготавливает строки таблицы проектов
    private List<string[]> GetProjects()
    {
        var rows = new List<string[]>
        {
            new[] { "ID", "Название", "Тип", "ID менеджера", "ID разработчика" }
        };

        var projects = _projectRepository.ReadProjects();

        rows.AddRange(
            projects.Select(project => new[]
            {
                project.Id.ToString(),
                project.Name,
                project.Type.ToString(),
                project.ManagerId.ToString(),
                project.DeveloperId.ToString()
            })
        );

        return rows;
    }
}
