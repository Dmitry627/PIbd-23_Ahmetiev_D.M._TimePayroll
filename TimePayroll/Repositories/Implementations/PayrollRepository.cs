using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimePayroll.Data;
using TimePayroll.Entities;

namespace TimePayroll.Repositories.Implementations;

// Хранит начисления зарплаты в PostgreSQL
public class PayrollRepository : IPayrollRepository
{
    private readonly Func<DataContext> _createContext;
    private readonly ILogger<PayrollRepository> _logger;

    public PayrollRepository(Func<DataContext> createContext, ILogger<PayrollRepository> logger)
    {
        _createContext = createContext;
        _logger = logger;
    }

    // Возвращает список начислений зарплаты
    public IEnumerable<Payroll> ReadPayrolls() {
        _logger.LogInformation("Чтение списка начислений зарплаты");
        try  {
            using var context = _createContext();
            var payrolls = context.Payrolls.AsNoTracking().ToList();
            _logger.LogInformation("Получено начислений: {Count}", payrolls.Count);
            return payrolls;
        }
        catch (Exception ex)  {
            _logger.LogError(ex, "Ошибка при чтении списка начислений зарплаты");
            throw;
        }
    }

    // Сохраняет начисление зарплаты
    public void CreatePayroll(Payroll payroll)
    {
        _logger.LogInformation("Сохранение начисления сотруднику {EmployeeId} за {PeriodMonth:yyyy-MM}",
            payroll.EmployeeId, payroll.PeriodMonth);
        try {
            using var context = _createContext();
            context.Payrolls.Add(payroll);
            context.SaveChanges();
            _logger.LogInformation("Сохранено начисление {PayrollId}", payroll.Id);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Ошибка при сохранении начисления сотруднику {EmployeeId} за {PeriodMonth:yyyy-MM}",
                payroll.EmployeeId, payroll.PeriodMonth);
            throw;
        }
    }
}
