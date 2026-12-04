using Microsoft.EntityFrameworkCore;
using TimePayroll.Entities;

namespace TimePayroll.Data;

// Связывает модели TimePayroll с базой данных
public class DataContext : DbContext
{
    public DbSet<Position> Positions => Set<Position>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<WorkEntry> WorkEntries => Set<WorkEntry>();

    public DbSet<EmployeeBonus> EmployeeBonuses => Set<EmployeeBonus>();

    public DbSet<Payroll> Payrolls => Set<Payroll>();

    // Настраивает подключение к PostgreSQL
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = Environment.GetEnvironmentVariable("TIMEPAYROLL_CONNECTION_STRING");
        // if (string.IsNullOrWhiteSpace(connectionString))
        //     throw new InvalidOperationException("Не задана переменная TIMEPAYROLL_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(connectionString)) {
            optionsBuilder.UseNpgsql();
            return;
        }
        optionsBuilder.UseNpgsql(connectionString);
    }

    // Настраивает таблицы, колонки и связи между ними
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настройка таблицы должностей
        modelBuilder.Entity<Position>()
            .ToTable("position");

        modelBuilder.Entity<Position>()
            .Property(position => position.HourlyRate)
            .HasColumnName("hourly_rate")
            .HasPrecision(10, 2);

        modelBuilder.Entity<Position>()
            .HasIndex(position => position.Name)
            .IsUnique();

        // Настройка таблицы сотрудников
        modelBuilder.Entity<Employee>()
            .ToTable("employee");

        modelBuilder.Entity<Employee>()
            .Property(employee => employee.PositionId)
            .HasColumnName("position_id");

        // Настройка таблицы проектов
        modelBuilder.Entity<Project>()
            .ToTable("project");

        modelBuilder.Entity<Project>()
            .Property(project => project.Type)
            .HasColumnName("type");

        modelBuilder.Entity<Project>()
            .Property(project => project.ManagerId)
            .HasColumnName("manager_id");

        modelBuilder.Entity<Project>()
            .Property(project => project.DeveloperId)
            .HasColumnName("developer_id");

        modelBuilder.Entity<Project>()
            .HasIndex(project => project.Name)
            .IsUnique();
            
        // Настройка таблицы записей рабочего времени
        modelBuilder.Entity<WorkEntry>()
            .ToTable("work_entry");

        modelBuilder.Entity<WorkEntry>()
            .Property(entry => entry.EmployeeId)
            .HasColumnName("employee_id");

        modelBuilder.Entity<WorkEntry>()
            .Property(entry => entry.ProjectId)
            .HasColumnName("project_id");

        modelBuilder.Entity<WorkEntry>()
            .Property(entry => entry.WorkType)
            .HasColumnName("work_type");

        modelBuilder.Entity<WorkEntry>()
            .Property(entry => entry.WorkDate)
            .HasColumnName("work_date")
            .HasColumnType("date");

        modelBuilder.Entity<WorkEntry>()
            .Property(entry => entry.Hours)
            .HasColumnName("hours")
            .HasPrecision(5, 2);

        // Настройка таблицы надбавок сотрудников
        modelBuilder.Entity<EmployeeBonus>()
            .ToTable("employee_bonus");

        modelBuilder.Entity<EmployeeBonus>()
            .Property(bonus => bonus.EmployeeId)
            .HasColumnName("employee_id");

        modelBuilder.Entity<EmployeeBonus>()
            .Property(bonus => bonus.BonusType)
            .HasColumnName("bonus_type");

        modelBuilder.Entity<EmployeeBonus>()
            .Property(bonus => bonus.StartDate)
            .HasColumnName("start_date")
            .HasColumnType("date");

        modelBuilder.Entity<EmployeeBonus>()
            .Property(bonus => bonus.EndDate)
            .HasColumnName("end_date")
            .HasColumnType("date");

        // Настройка таблицы начислений зарплаты
        modelBuilder.Entity<Payroll>()
            .ToTable("payroll");

        modelBuilder.Entity<Payroll>()
            .Property(payroll => payroll.EmployeeId)
            .HasColumnName("employee_id");

        modelBuilder.Entity<Payroll>()
            .Property(payroll => payroll.PeriodMonth)
            .HasColumnName("period_month")
            .HasColumnType("date");

        modelBuilder.Entity<Payroll>()
            .Property(payroll => payroll.TotalHours)
            .HasColumnName("total_hours")
            .HasPrecision(8, 2);

        modelBuilder.Entity<Payroll>()
            .Property(payroll => payroll.BaseSalary)
            .HasColumnName("base_salary")
            .HasPrecision(12, 2);

        modelBuilder.Entity<Payroll>()
            .Property(payroll => payroll.BonusAmount)
            .HasColumnName("bonus_amount")
            .HasPrecision(12, 2);

        modelBuilder.Entity<Payroll>()
            .Property(payroll => payroll.TotalSalary)
            .HasColumnName("total_salary")
            .HasPrecision(12, 2);
                
        // Настройка связей между таблицами
        modelBuilder.Entity<Employee>()
            .HasOne<Position>()
            .WithMany()
            .HasForeignKey(employee => employee.PositionId);

        modelBuilder.Entity<Project>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(project => project.DeveloperId);

        modelBuilder.Entity<Project>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(project => project.ManagerId);

        modelBuilder.Entity<WorkEntry>()
            .HasOne(entry => entry.Employee)
            .WithMany();
        
        modelBuilder.Entity<WorkEntry>()
            .HasOne<Project>()
            .WithMany()
            .HasForeignKey(entry => entry.ProjectId);

        modelBuilder.Entity<EmployeeBonus>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(bonus => bonus.EmployeeId);
            
        modelBuilder.Entity<Payroll>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(payroll => payroll.EmployeeId);
    }
}
