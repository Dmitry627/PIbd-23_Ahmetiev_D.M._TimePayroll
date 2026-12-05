using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog;
using TimePayroll.Data;
using TimePayroll.Entities.Enums;
using TimePayroll.Repositories;
using TimePayroll.Repositories.Implementations;
using TimePayroll.Services;
using Unity;

namespace TimePayroll;

// Запускает приложение и настраивает контейнер Unity
internal static class Program
{
    // Настраивает Windows Forms и запускает главную форму через Unity
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var container = CreateContainer();
        Application.Run(container.Resolve<MainForm>());
    }

    // Создает контейнер Unity и связывает интерфейсы репозиториев с реализациями
    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();
        container.RegisterInstance<ILoggerFactory>(CreateLoggerFactory());
        container.RegisterType(typeof(ILogger<>), typeof(Logger<>));
        container.RegisterType<DataContext>();
        container.RegisterFactory<Func<DataContext>>(c => () => c.Resolve<DataContext>());
        container.RegisterType<IWorkEntryRepository, WorkEntryRepository>();
        container.RegisterType<IProjectRepository, ProjectRepository>();
        container.RegisterType<IPositionRepository, PositionRepository>();
        container.RegisterType<IEmployeeRepository, EmployeeRepository>();
        container.RegisterType<IEmployeeBonusRepository, EmployeeBonusRepository>();
        container.RegisterType<IPayrollRepository, PayrollRepository>();
        container.RegisterInstance(new PayrollRates(
            workCoefficients: new Dictionary<WorkType, decimal>() {
                { WorkType.Analysis, 1.0m },
                { WorkType.Development, 1.2m },
                { WorkType.Testing, 1.0m },
                { WorkType.SystemSupport, 1.1m }
            },
            bonusPercentages: new Dictionary<BonusType, decimal> {
                { BonusType.Experience, 10m },
                { BonusType.Qualification, 15m },
                { BonusType.Performance, 10m },
                { BonusType.ProjectComplexity, 20m }
            }));
        return container;
    }

    // Загружает настройки логирования из папки приложения
    private static ILoggerFactory CreateLoggerFactory()
    {
        var applicationDirectory = new DirectoryInfo(AppContext.BaseDirectory);
        var projectDirectory = applicationDirectory;

        while (projectDirectory is not null &&
               !File.Exists(Path.Combine(projectDirectory.FullName, "TimePayroll.csproj"))) {
            projectDirectory = projectDirectory.Parent;
        }

        var logDirectory = projectDirectory?.FullName ?? applicationDirectory.FullName;
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Serilog:WriteTo:0:Args:path"] = Path.Combine(logDirectory, "Logs", "timepayroll-.log")
            })
            .Build();

        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        return LoggerFactory.Create(builder => builder.AddSerilog(logger, dispose: true));
    }
}
