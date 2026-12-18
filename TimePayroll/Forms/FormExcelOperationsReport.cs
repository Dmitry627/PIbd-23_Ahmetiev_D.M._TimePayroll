using TimePayroll.Reports;
using Unity;

namespace TimePayroll.Forms;

// Форма создания отчета по операциям
public partial class FormExcelOperationsReport : Form
{
    // Хранит контейнер для получения отчета
    private readonly IUnityContainer _container;

    // Создает форму и получает контейнер Unity
    public FormExcelOperationsReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    // Создает Excel-отчет за выбранный период
    private void buttonBuild_Click(object sender, EventArgs e)
    {
        var startDate = dateTimePickerStart.Value.Date;
        var endDate = dateTimePickerEnd.Value.Date;

        if (startDate > endDate) {
            MessageBox.Show(
                "Начало периода не может быть позже окончания",
                "Создание отчёта",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        using var dialog = new SaveFileDialog {
            Filter = "Документ Excel (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            AddExtension = true
        };

        if (dialog.ShowDialog() is not DialogResult.OK)
            return;

        try {
            var report = _container.Resolve<ExcelOperationsReport>();
            var result = report.CreateExcel(dialog.FileName, startDate, endDate);

            if (result) {
                MessageBox.Show(
                    "Отчёт успешно создан",
                    "Создание отчёта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else {
                MessageBox.Show(
                    "Не удалось создать отчёт. Подробности записаны в журнал",
                    "Создание отчёта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        catch (Exception ex) {
            MessageBox.Show(
                ex.Message,
                "Не удалось создать отчёт",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
