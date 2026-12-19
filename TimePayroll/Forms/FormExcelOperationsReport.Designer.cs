namespace TimePayroll.Forms;

partial class FormExcelOperationsReport
{
    private System.ComponentModel.IContainer components = null;

    // Освобождает ресурсы формы
    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    // Создает элементы формы и подключает события
    private void InitializeComponent()
    {
        labelStartDate = new Label();
        labelEndDate = new Label();
        dateTimePickerStart = new DateTimePicker();
        dateTimePickerEnd = new DateTimePicker();
        labelEmployee = new Label();
        comboBoxEmployee = new ComboBox();
        buttonBuild = new Button();
        SuspendLayout();
        // 
        // labelStartDate
        // 
        labelStartDate.AutoSize = true;
        labelStartDate.Location = new Point(12, 20);
        labelStartDate.Name = "labelStartDate";
        labelStartDate.Size = new Size(93, 15);
        labelStartDate.TabIndex = 0;
        labelStartDate.Text = "Начало периода";
        // 
        // dateTimePickerStart
        // 
        dateTimePickerStart.Format = DateTimePickerFormat.Short;
        dateTimePickerStart.Location = new Point(137, 16);
        dateTimePickerStart.Name = "dateTimePickerStart";
        dateTimePickerStart.Size = new Size(140, 23);
        dateTimePickerStart.TabIndex = 1;
        // 
        // labelEndDate
        // 
        labelEndDate.AutoSize = true;
        labelEndDate.Location = new Point(12, 55);
        labelEndDate.Name = "labelEndDate";
        labelEndDate.Size = new Size(88, 15);
        labelEndDate.TabIndex = 2;
        labelEndDate.Text = "Конец периода";
        // 
        // dateTimePickerEnd
        // 
        dateTimePickerEnd.Format = DateTimePickerFormat.Short;
        dateTimePickerEnd.Location = new Point(137, 51);
        dateTimePickerEnd.Name = "dateTimePickerEnd";
        dateTimePickerEnd.Size = new Size(140, 23);
        dateTimePickerEnd.TabIndex = 3;
        // 
        // labelEmployee
        //
        labelEmployee.AutoSize = true;
        labelEmployee.Location = new Point(12, 90);
        labelEmployee.Name = "labelEmployee";
        labelEmployee.Text = "Сотрудник";
        //
        // comboBoxEmployee
        //
        comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxEmployee.Location = new Point(137, 86);
        comboBoxEmployee.Name = "comboBoxEmployee";
        comboBoxEmployee.Size = new Size(200, 23);
        comboBoxEmployee.TabIndex = 4;
        //
        // buttonBuild
        //
        buttonBuild.Location = new Point(197, 125);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(140, 23);
        buttonBuild.TabIndex = 5;
        buttonBuild.Text = "Создать отчёт";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += buttonBuild_Click;
        // 
        // FormExcelOperationsReport
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(355, 170);
        Controls.Add(buttonBuild);
        Controls.Add(comboBoxEmployee);
        Controls.Add(labelEmployee);
        Controls.Add(dateTimePickerEnd);
        Controls.Add(dateTimePickerStart);
        Controls.Add(labelEndDate);
        Controls.Add(labelStartDate);
        Name = "FormExcelOperationsReport";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Отчёт по операциям";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelStartDate;
    private Label labelEndDate;
    private DateTimePicker dateTimePickerStart;
    private DateTimePicker dateTimePickerEnd;
    private Label labelEmployee;
    private ComboBox comboBoxEmployee;
    private Button buttonBuild;
}
