namespace TimePayroll.Forms;

partial class FormPdfWorkTimeReport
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
        labelDate = new Label();
        dateTimePickerDate = new DateTimePicker();
        buttonBuild = new Button();
        SuspendLayout();
        // 
        // labelDate
        // 
        labelDate.AutoSize = true;
        labelDate.Location = new Point(12, 20);
        labelDate.Name = "labelDate";
        labelDate.Size = new Size(80, 15);
        labelDate.TabIndex = 0;
        labelDate.Text = "Дата отчёта";
        // 
        // dateTimePickerDate
        // 
        dateTimePickerDate.Format = DateTimePickerFormat.Short;
        dateTimePickerDate.Location = new Point(137, 16);
        dateTimePickerDate.Name = "dateTimePickerDate";
        dateTimePickerDate.Size = new Size(140, 23);
        dateTimePickerDate.TabIndex = 1;
        // 
        // buttonBuild
        // 
        buttonBuild.Location = new Point(137, 55);
        buttonBuild.Name = "buttonBuild";
        buttonBuild.Size = new Size(140, 23);
        buttonBuild.TabIndex = 2;
        buttonBuild.Text = "Создать отчёт";
        buttonBuild.UseVisualStyleBackColor = true;
        buttonBuild.Click += buttonBuild_Click;
        // 
        // FormPdfWorkTimeReport
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(305, 100);
        Controls.Add(buttonBuild);
        Controls.Add(dateTimePickerDate);
        Controls.Add(labelDate);
        Name = "FormPdfWorkTimeReport";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Отчёт по рабочему времени";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelDate;
    private DateTimePicker dateTimePickerDate;
    private Button buttonBuild;
}
