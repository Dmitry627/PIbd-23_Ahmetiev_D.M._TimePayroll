namespace TimePayroll.Forms
{
    partial class FormWordReferenceReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            checkBoxPositions = new CheckBox();
            checkBoxEmployees = new CheckBox();
            checkBoxProjects = new CheckBox();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // checkBoxPositions
            // 
            checkBoxPositions.AutoSize = true;
            checkBoxPositions.Location = new Point(12, 23);
            checkBoxPositions.Name = "checkBoxPositions";
            checkBoxPositions.Size = new Size(89, 19);
            checkBoxPositions.TabIndex = 0;
            checkBoxPositions.Text = "Должности";
            checkBoxPositions.UseVisualStyleBackColor = true;
            // 
            // checkBoxEmployees
            // 
            checkBoxEmployees.AutoSize = true;
            checkBoxEmployees.Location = new Point(12, 48);
            checkBoxEmployees.Name = "checkBoxEmployees";
            checkBoxEmployees.Size = new Size(85, 19);
            checkBoxEmployees.TabIndex = 1;
            checkBoxEmployees.Text = "Работники";
            checkBoxEmployees.UseVisualStyleBackColor = true;
            // 
            // checkBoxProjects
            // 
            checkBoxProjects.AutoSize = true;
            checkBoxProjects.Location = new Point(12, 73);
            checkBoxProjects.Name = "checkBoxProjects";
            checkBoxProjects.Size = new Size(75, 19);
            checkBoxProjects.TabIndex = 2;
            checkBoxProjects.Text = "Проекты";
            checkBoxProjects.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(160, 48);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(108, 23);
            buttonBuild.TabIndex = 3;
            buttonBuild.Text = "Создать отчёт";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += buttonBuild_Click;
            // 
            // FormWordReferenceReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 112);
            Controls.Add(buttonBuild);
            Controls.Add(checkBoxProjects);
            Controls.Add(checkBoxEmployees);
            Controls.Add(checkBoxPositions);
            Name = "FormWordReferenceReport";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчёт по справочникам";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxPositions;
        private CheckBox checkBoxEmployees;
        private CheckBox checkBoxProjects;
        private Button buttonBuild;
    }
}