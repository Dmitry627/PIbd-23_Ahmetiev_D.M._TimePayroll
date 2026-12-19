using Microsoft.Extensions.Logging;
using TimePayroll.Builders;
using TimePayroll.Repositories;

namespace TimePayroll.Reports;

// Формирует Excel-отчет по операциям работников
public class ExcelOperationsReport
{
    // Предоставляет список работников
    private readonly IEmployeeRepository _employeeRepository;

    // Предоставляет записи рабочего времени
    private readonly IWorkEntryRepository _workEntryRepository;

    // Предоставляет надбавки работников
    private readonly IEmployeeBonusRepository _bonusRepository;

    // Предоставляет начисления зарплаты
    private readonly IPayrollRepository _payrollRepository;

    // Записывает сведения о создании отчета
    private readonly ILogger<ExcelOperationsReport> _logger;

    // Принимает репозитории и логгер отчета
    public ExcelOperationsReport(IEmployeeRepository employeeRepository, IWorkEntryRepository workEntryRepository, IEmployeeBonusRepository bonusRepository, IPayrollRepository payrollRepository, ILogger<ExcelOperationsReport> logger)
    {
        _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        _workEntryRepository = workEntryRepository ?? throw new ArgumentNullException(nameof(workEntryRepository));
        _bonusRepository = bonusRepository ?? throw new ArgumentNullException(nameof(bonusRepository));
        _payrollRepository = payrollRepository ?? throw new ArgumentNullException(nameof(payrollRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // Создает отчет по операциям за выбранный период включительно
    public bool CreateExcel(string filePath, DateTime startDate, DateTime endDate, long? employeeId = null)
    {
        try {
            startDate = startDate.Date;
            endDate = endDate.Date;
            _logger.LogInformation(
                "Создание Excel-отчета {FilePath} за период {StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}, сотрудник {EmployeeId}",
                filePath, startDate, endDate, employeeId);

            if (startDate > endDate)
                throw new ArgumentException("Начало периода не может быть позже окончания");

            var firstMonth = new DateTime(startDate.Year, startDate.Month, 1);
            var lastMonth = new DateTime(endDate.Year, endDate.Month, 1);
            var hoursByEmployee = _workEntryRepository.ReadWorkEntries()
                .Where(entry => entry.WorkDate.Date >= startDate && entry.WorkDate.Date <= endDate)
                .GroupBy(entry => entry.EmployeeId)
                .ToDictionary(group => group.Key, group => group.Sum(entry => entry.Hours));

            var bonusesByEmployee = _bonusRepository.ReadEmployeeBonuses()
                .Where(bonus => bonus.StartDate.Date <= endDate && bonus.EndDate.Date >= startDate)
                .GroupBy(bonus => bonus.EmployeeId)
                .ToDictionary(group => group.Key, group => group.Count());

            var salaryByEmployee = _payrollRepository.ReadPayrolls()
                .Where(payroll => new DateTime(payroll.PeriodMonth.Year, payroll.PeriodMonth.Month, 1) >= firstMonth
                    && new DateTime(payroll.PeriodMonth.Year, payroll.PeriodMonth.Month, 1) <= lastMonth)
                .GroupBy(payroll => payroll.EmployeeId)
                .ToDictionary(group => group.Key, group => group.Sum(payroll => payroll.TotalSalary));

            var selectedEmployees = _employeeRepository.ReadEmployees()
                .Where(employee => !employeeId.HasValue || employee.Id == employeeId.Value)
                .ToList();

            if (employeeId.HasValue && selectedEmployees.Count == 0)
                throw new InvalidOperationException("Выбранный сотрудник не найден");

            var employees = selectedEmployees
                .Select(employee => new {
                    employee.Id,
                    employee.FirstName,
                    employee.SecondName,
                    Hours = hoursByEmployee.GetValueOrDefault(employee.Id),
                    BonusCount = bonusesByEmployee.GetValueOrDefault(employee.Id),
                    Salary = salaryByEmployee.GetValueOrDefault(employee.Id)
                })
                .OrderBy(employee => employee.SecondName)
                .ThenBy(employee => employee.FirstName)
                .ThenBy(employee => employee.Id)
                .ToList();

            var rows = new List<string[]> {
                new[] { "ID", "Фамилия", "Имя", "Часы", "Записи о надбавках", "Начислено" }
            };
            rows.AddRange(employees.Select(employee => new[] {
                employee.Id.ToString(),
                employee.SecondName,
                employee.FirstName,
                employee.Hours.ToString("F2"),
                employee.BonusCount.ToString(),
                employee.Salary.ToString("F2")
            }));
            rows.Add(new[] {
                "Итого", "", "",
                employees.Sum(employee => employee.Hours).ToString("F2"),
                employees.Sum(employee => employee.BonusCount).ToString(),
                employees.Sum(employee => employee.Salary).ToString("F2")
            });

            new ExcelBuilder(filePath)
                .AddHeader("Отчет по операциям работников")
                .AddParagraph($"Период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}")
                .AddParagraph(employeeId.HasValue
                    ? $"Сотрудник: {selectedEmployees[0].SecondName} {selectedEmployees[0].FirstName} (ID {employeeId.Value})"
                    : "Сотрудники: все")
                .AddParagraph("Начисления за полные месяцы, пересекающие период")
                .AddTable(new[] { 10, 22, 22, 14, 23, 18 }, rows)
                .Build();

            _logger.LogInformation("Excel-отчет сохранен в {FilePath}", filePath);
            return true;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при создании Excel-отчета {FilePath}", filePath);
            return false;
        }
    }
}
