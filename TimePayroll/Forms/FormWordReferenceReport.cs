using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TimePayroll.Reports;
using Unity;

namespace TimePayroll.Forms
{
    public partial class FormWordReferenceReport : Form
    {
        // Хранит контейнер для получения отчета
        private readonly IUnityContainer _container;

        public FormWordReferenceReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            if (!checkBoxPositions.Checked && !checkBoxEmployees.Checked && !checkBoxProjects.Checked) {
                MessageBox.Show(
                    "Выберите хотя бы один справочник",
                    "Создание отчёта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            using var dialog = new SaveFileDialog {
                Filter = "Документ Word (*.docx)|*.docx",
                DefaultExt = "docx",
                AddExtension = true
            };

            if (dialog.ShowDialog() is not DialogResult.OK) return;
            
            var report = _container.Resolve<WordReferenceReport>();

            var result = report.CreateDoc(
                dialog.FileName,
                checkBoxPositions.Checked,
                checkBoxEmployees.Checked,
                checkBoxProjects.Checked
            );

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
    }
}
