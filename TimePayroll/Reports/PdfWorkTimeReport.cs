using Microsoft.Extensions.Logging;
using TimePayroll.Builders;
using TimePayroll.Repositories;

namespace TimePayroll.Reports;

// Формирует PDF-отчет о распределении рабочего времени
public class PdfWorkTimeReport
{
    // Предоставляет записи рабочего времени
    private readonly IWorkEntryRepository _workEntryRepository;

    // Предоставляет названия проектов
    private readonly IProjectRepository _projectRepository;

    // Записывает сведения о создании отчета
    private readonly ILogger<PdfWorkTimeReport> _logger;

    // Принимает репозитории и логгер отчета
    public PdfWorkTimeReport(
        IWorkEntryRepository workEntryRepository,
        IProjectRepository projectRepository,
        ILogger<PdfWorkTimeReport> logger)
    {
        _workEntryRepository = workEntryRepository ?? throw new ArgumentNullException(nameof(workEntryRepository));
        _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // Создает диаграмму распределения часов по проектам за выбранный день
    public bool CreatePdf(string filePath, DateTime date)
    {
        try {
            date = date.Date;
            _logger.LogInformation("Создание PDF-отчета {FilePath} на дату {Date:yyyy-MM-dd}", filePath, date);

            var projectNames = _projectRepository.ReadProjects()
                .ToDictionary(project => project.Id, project => project.Name);

            var chartData = _workEntryRepository.ReadWorkEntries()
                .Where(entry => entry.WorkDate.Date == date)
                .GroupBy(entry => entry.ProjectId)
                .Select(group => (
                    Caption: projectNames.GetValueOrDefault(group.Key) ?? $"Проект {group.Key}",
                    Value: (double)group.Sum(entry => entry.Hours)
                ))
                .Where(item => item.Value > 0)
                .OrderBy(item => item.Caption)
                .ToList();

            if (chartData.Count is 0)
                throw new InvalidOperationException("За выбранную дату нет записей с положительным количеством часов");

            new PdfBuilder(filePath)
                .AddHeader("Распределение рабочего времени")
                .AddParagraph($"Дата: {date:dd.MM.yyyy}")
                .AddPieChart("Часы по проектам", chartData)
                .Build();

            _logger.LogInformation("PDF-отчет сохранен в {FilePath}", filePath);
            return true;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при создании PDF-отчета {FilePath}", filePath);
            return false;
        }
    }
}
