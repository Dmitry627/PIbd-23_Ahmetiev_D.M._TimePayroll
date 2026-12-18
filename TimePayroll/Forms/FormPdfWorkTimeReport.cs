using TimePayroll.Reports;
using Unity;

namespace TimePayroll.Forms;

// Форма создания отчета о рабочем времени
public partial class FormPdfWorkTimeReport : Form
{
    // Хранит контейнер для получения отчета
    private readonly IUnityContainer _container;

    // Создает форму и получает контейнер Unity
    public FormPdfWorkTimeReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    // Создает PDF-отчет за выбранный день
    private void buttonBuild_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog {
            Filter = "Документ PDF (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true
        };

        if (dialog.ShowDialog() is not DialogResult.OK)
            return;

        try {
            var report = _container.Resolve<PdfWorkTimeReport>();
            var result = report.CreatePdf(dialog.FileName, dateTimePickerDate.Value.Date);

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
