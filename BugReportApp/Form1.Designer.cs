namespace BugReportApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblSteps = new System.Windows.Forms.Label();
            this.txtSteps = new System.Windows.Forms.TextBox();
            this.lblExpected = new System.Windows.Forms.Label();
            this.txtExpected = new System.Windows.Forms.TextBox();
            this.lblActual = new System.Windows.Forms.Label();
            this.txtActual = new System.Windows.Forms.TextBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.lblBugType = new System.Windows.Forms.Label();
            this.cmbBugType = new System.Windows.Forms.ComboBox();
            this.lblDateFound = new System.Windows.Forms.Label();
            this.dtpDateFound = new System.Windows.Forms.DateTimePicker();
            this.lblReporter = new System.Windows.Forms.Label();
            this.txtReporter = new System.Windows.Forms.TextBox();
            this.btnAttachScreenshot = new System.Windows.Forms.Button();
            this.lblScreenshot = new System.Windows.Forms.Label();
            this.lblScreenshotPath = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.btnViewReports = new System.Windows.Forms.Button();
            this.lblFolderInfo = new System.Windows.Forms.Label();
            this.lblReportsFolder = new System.Windows.Forms.Label();
            this.textBoxId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(64, 13);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Заголовок:";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(120, 12);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(310, 20);
            this.txtTitle.TabIndex = 1;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(12, 45);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(60, 13);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Описание:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(120, 42);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(310, 60);
            this.txtDescription.TabIndex = 3;
            // 
            // lblSteps
            // 
            this.lblSteps.AutoSize = true;
            this.lblSteps.Location = new System.Drawing.Point(12, 120);
            this.lblSteps.Name = "lblSteps";
            this.lblSteps.Size = new System.Drawing.Size(71, 26);
            this.lblSteps.TabIndex = 4;
            this.lblSteps.Text = "Шаги к\r\nповторению:";
            // 
            // txtSteps
            // 
            this.txtSteps.Location = new System.Drawing.Point(120, 117);
            this.txtSteps.Multiline = true;
            this.txtSteps.Name = "txtSteps";
            this.txtSteps.Size = new System.Drawing.Size(310, 60);
            this.txtSteps.TabIndex = 5;
            // 
            // lblExpected
            // 
            this.lblExpected.AutoSize = true;
            this.lblExpected.Location = new System.Drawing.Point(12, 195);
            this.lblExpected.Name = "lblExpected";
            this.lblExpected.Size = new System.Drawing.Size(72, 26);
            this.lblExpected.TabIndex = 6;
            this.lblExpected.Text = "Ожидаемый \r\nрезультат:";
            // 
            // txtExpected
            // 
            this.txtExpected.Location = new System.Drawing.Point(120, 192);
            this.txtExpected.Multiline = true;
            this.txtExpected.Name = "txtExpected";
            this.txtExpected.Size = new System.Drawing.Size(310, 40);
            this.txtExpected.TabIndex = 7;
            // 
            // lblActual
            // 
            this.lblActual.AutoSize = true;
            this.lblActual.Location = new System.Drawing.Point(12, 250);
            this.lblActual.Name = "lblActual";
            this.lblActual.Size = new System.Drawing.Size(76, 26);
            this.lblActual.TabIndex = 8;
            this.lblActual.Text = "Фактический\r\nрезультат:";
            // 
            // txtActual
            // 
            this.txtActual.Location = new System.Drawing.Point(120, 247);
            this.txtActual.Multiline = true;
            this.txtActual.Name = "txtActual";
            this.txtActual.Size = new System.Drawing.Size(310, 40);
            this.txtActual.TabIndex = 9;
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(12, 300);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(64, 13);
            this.lblPriority.TabIndex = 10;
            this.lblPriority.Text = "Приоритет:";
            // 
            // cmbPriority
            // 
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriority.FormattingEnabled = true;
            this.cmbPriority.Location = new System.Drawing.Point(120, 297);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.Size = new System.Drawing.Size(150, 21);
            this.cmbPriority.TabIndex = 11;
            // 
            // lblBugType
            // 
            this.lblBugType.AutoSize = true;
            this.lblBugType.Location = new System.Drawing.Point(12, 330);
            this.lblBugType.Name = "lblBugType";
            this.lblBugType.Size = new System.Drawing.Size(29, 13);
            this.lblBugType.TabIndex = 12;
            this.lblBugType.Text = "Тип:";
            // 
            // cmbBugType
            // 
            this.cmbBugType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBugType.FormattingEnabled = true;
            this.cmbBugType.Location = new System.Drawing.Point(120, 327);
            this.cmbBugType.Name = "cmbBugType";
            this.cmbBugType.Size = new System.Drawing.Size(150, 21);
            this.cmbBugType.TabIndex = 13;
            // 
            // lblDateFound
            // 
            this.lblDateFound.AutoSize = true;
            this.lblDateFound.Location = new System.Drawing.Point(12, 360);
            this.lblDateFound.Name = "lblDateFound";
            this.lblDateFound.Size = new System.Drawing.Size(106, 13);
            this.lblDateFound.TabIndex = 14;
            this.lblDateFound.Text = "Дата обнаружения:";
            // 
            // dtpDateFound
            // 
            this.dtpDateFound.Location = new System.Drawing.Point(120, 357);
            this.dtpDateFound.Name = "dtpDateFound";
            this.dtpDateFound.Size = new System.Drawing.Size(150, 20);
            this.dtpDateFound.TabIndex = 15;
            // 
            // lblReporter
            // 
            this.lblReporter.AutoSize = true;
            this.lblReporter.Location = new System.Drawing.Point(12, 390);
            this.lblReporter.Name = "lblReporter";
            this.lblReporter.Size = new System.Drawing.Size(76, 13);
            this.lblReporter.TabIndex = 16;
            this.lblReporter.Text = "Отправитель:";
            // 
            // txtReporter
            // 
            this.txtReporter.Location = new System.Drawing.Point(120, 387);
            this.txtReporter.Name = "txtReporter";
            this.txtReporter.Size = new System.Drawing.Size(150, 20);
            this.txtReporter.TabIndex = 17;
            // 
            // btnAttachScreenshot
            // 
            this.btnAttachScreenshot.Location = new System.Drawing.Point(12, 420);
            this.btnAttachScreenshot.Name = "btnAttachScreenshot";
            this.btnAttachScreenshot.Size = new System.Drawing.Size(90, 23);
            this.btnAttachScreenshot.TabIndex = 18;
            this.btnAttachScreenshot.Text = "Прикрепить скриншот";
            this.btnAttachScreenshot.UseVisualStyleBackColor = true;
            this.btnAttachScreenshot.Click += new System.EventHandler(this.btnAttachScreenshot_Click);
            // 
            // lblScreenshot
            // 
            this.lblScreenshot.AutoSize = true;
            this.lblScreenshot.Location = new System.Drawing.Point(117, 425);
            this.lblScreenshot.Name = "lblScreenshot";
            this.lblScreenshot.Size = new System.Drawing.Size(60, 13);
            this.lblScreenshot.TabIndex = 19;
            this.lblScreenshot.Text = "Скриншот:";
            // 
            // lblScreenshotPath
            // 
            this.lblScreenshotPath.AutoSize = true;
            this.lblScreenshotPath.ForeColor = System.Drawing.Color.Gray;
            this.lblScreenshotPath.Location = new System.Drawing.Point(187, 425);
            this.lblScreenshotPath.Name = "lblScreenshotPath";
            this.lblScreenshotPath.Size = new System.Drawing.Size(84, 13);
            this.lblScreenshotPath.TabIndex = 20;
            this.lblScreenshotPath.Text = "Не прикреплен";
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(224, 470);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(100, 23);
            this.btnSubmit.TabIndex = 21;
            this.btnSubmit.Text = "Отправить";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(330, 470);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 23);
            this.btnClear.TabIndex = 22;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Location = new System.Drawing.Point(12, 470);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(100, 23);
            this.btnSelectFolder.TabIndex = 23;
            this.btnSelectFolder.Text = "Выбрать папку";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // btnViewReports
            // 
            this.btnViewReports.Location = new System.Drawing.Point(118, 470);
            this.btnViewReports.Name = "btnViewReports";
            this.btnViewReports.Size = new System.Drawing.Size(100, 23);
            this.btnViewReports.TabIndex = 24;
            this.btnViewReports.Text = "Все отчеты";
            this.btnViewReports.UseVisualStyleBackColor = true;
            this.btnViewReports.Click += new System.EventHandler(this.btnViewReports_Click);
            // 
            // lblFolderInfo
            // 
            this.lblFolderInfo.AutoSize = true;
            this.lblFolderInfo.Location = new System.Drawing.Point(12, 450);
            this.lblFolderInfo.Name = "lblFolderInfo";
            this.lblFolderInfo.Size = new System.Drawing.Size(62, 13);
            this.lblFolderInfo.TabIndex = 25;
            this.lblFolderInfo.Text = "Path report:";
            // 
            // lblReportsFolder
            // 
            this.lblReportsFolder.AutoSize = true;
            this.lblReportsFolder.ForeColor = System.Drawing.Color.Gray;
            this.lblReportsFolder.Location = new System.Drawing.Point(74, 450);
            this.lblReportsFolder.Name = "lblReportsFolder";
            this.lblReportsFolder.Size = new System.Drawing.Size(34, 13);
            this.lblReportsFolder.TabIndex = 26;
            this.lblReportsFolder.Text = "patch";
            // 
            // textBoxId
            // 
            this.textBoxId.Location = new System.Drawing.Point(308, 387);
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.Size = new System.Drawing.Size(122, 20);
            this.textBoxId.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(281, 390);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 13);
            this.label1.TabIndex = 28;
            this.label1.Text = "ID:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(442, 504);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxId);
            this.Controls.Add(this.lblReportsFolder);
            this.Controls.Add(this.lblFolderInfo);
            this.Controls.Add(this.btnViewReports);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.lblScreenshotPath);
            this.Controls.Add(this.lblScreenshot);
            this.Controls.Add(this.btnAttachScreenshot);
            this.Controls.Add(this.txtReporter);
            this.Controls.Add(this.lblReporter);
            this.Controls.Add(this.dtpDateFound);
            this.Controls.Add(this.lblDateFound);
            this.Controls.Add(this.cmbBugType);
            this.Controls.Add(this.lblBugType);
            this.Controls.Add(this.cmbPriority);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.txtActual);
            this.Controls.Add(this.lblActual);
            this.Controls.Add(this.txtExpected);
            this.Controls.Add(this.lblExpected);
            this.Controls.Add(this.txtSteps);
            this.Controls.Add(this.lblSteps);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bug Report System";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblSteps;
        private System.Windows.Forms.TextBox txtSteps;
        private System.Windows.Forms.Label lblExpected;
        private System.Windows.Forms.TextBox txtExpected;
        private System.Windows.Forms.Label lblActual;
        private System.Windows.Forms.TextBox txtActual;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.Label lblBugType;
        private System.Windows.Forms.ComboBox cmbBugType;
        private System.Windows.Forms.Label lblDateFound;
        private System.Windows.Forms.DateTimePicker dtpDateFound;
        private System.Windows.Forms.Label lblReporter;
        private System.Windows.Forms.TextBox txtReporter;
        private System.Windows.Forms.Button btnAttachScreenshot;
        private System.Windows.Forms.Label lblScreenshot;
        private System.Windows.Forms.Label lblScreenshotPath;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.Button btnViewReports;
        private System.Windows.Forms.Label lblFolderInfo;
        private System.Windows.Forms.Label lblReportsFolder;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.Label label1;
    }
}