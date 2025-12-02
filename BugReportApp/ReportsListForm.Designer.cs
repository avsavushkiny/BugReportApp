namespace BugReportApp
{
    partial class ReportsListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView listViewReports;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnOpenReport;
        private System.Windows.Forms.Button btnDeleteReport;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblFolderInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsListForm));
            this.listViewReports = new System.Windows.Forms.ListView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnOpenReport = new System.Windows.Forms.Button();
            this.btnDeleteReport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblFolderInfo = new System.Windows.Forms.Label();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnZip = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listViewReports
            // 
            this.listViewReports.FullRowSelect = true;
            this.listViewReports.GridLines = true;
            this.listViewReports.HideSelection = false;
            this.listViewReports.Location = new System.Drawing.Point(10, 40);
            this.listViewReports.Name = "listViewReports";
            this.listViewReports.Size = new System.Drawing.Size(760, 380);
            this.listViewReports.TabIndex = 0;
            this.listViewReports.UseCompatibleStateImageBehavior = false;
            this.listViewReports.View = System.Windows.Forms.View.Details;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(10, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 23);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnOpenReport
            // 
            this.btnOpenReport.Location = new System.Drawing.Point(96, 10);
            this.btnOpenReport.Name = "btnOpenReport";
            this.btnOpenReport.Size = new System.Drawing.Size(100, 23);
            this.btnOpenReport.TabIndex = 2;
            this.btnOpenReport.Text = "Открыть отчет";
            this.btnOpenReport.Click += new System.EventHandler(this.BtnOpenReport_Click);
            // 
            // btnDeleteReport
            // 
            this.btnDeleteReport.Location = new System.Drawing.Point(202, 10);
            this.btnDeleteReport.Name = "btnDeleteReport";
            this.btnDeleteReport.Size = new System.Drawing.Size(100, 23);
            this.btnDeleteReport.TabIndex = 3;
            this.btnDeleteReport.Text = "Удалить отчет";
            this.btnDeleteReport.Click += new System.EventHandler(this.BtnDeleteReport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(690, 430);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Закрыть";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblFolderInfo
            // 
            this.lblFolderInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblFolderInfo.Location = new System.Drawing.Point(10, 430);
            this.lblFolderInfo.Name = "lblFolderInfo";
            this.lblFolderInfo.Size = new System.Drawing.Size(500, 20);
            this.lblFolderInfo.TabIndex = 5;
            this.lblFolderInfo.Text = "Path report:";
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Location = new System.Drawing.Point(670, 10);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(100, 23);
            this.btnExportExcel.TabIndex = 6;
            this.btnExportExcel.Text = "Экспорт в Excel";
            this.btnExportExcel.Click += new System.EventHandler(this.BtnExportExcel_Click);
            // 
            // btnZip
            // 
            this.btnZip.Location = new System.Drawing.Point(564, 10);
            this.btnZip.Name = "btnZip";
            this.btnZip.Size = new System.Drawing.Size(100, 23);
            this.btnZip.TabIndex = 7;
            this.btnZip.Text = "Архивировать";
            this.btnZip.Click += new System.EventHandler(this.BtnZip_Click);
            // 
            // ReportsListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(781, 465);
            this.Controls.Add(this.btnZip);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.listViewReports);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnOpenReport);
            this.Controls.Add(this.btnDeleteReport);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblFolderInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ReportsListForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Список баг-репортов";
            this.ResumeLayout(false);

        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnZip;
    }
}