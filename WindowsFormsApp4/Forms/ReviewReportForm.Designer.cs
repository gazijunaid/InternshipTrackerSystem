using System.Windows.Forms;
using System.Drawing;
namespace InternshipTrackerSystem.Forms
{
    partial class ReviewReportForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label label1;
        private Label lblStudentName;
        private Label label2;
        private Label lblReportTitle;
        private Label label3;
        private Label lblReviewDate;
        private Label label4;
        private TextBox txtReportContent;
        private Label label5;
        private TextBox txtFeedback;
        private Button btnSubmitFeedback;
        private Button btnCancel;
        private CheckBox chkApprove;
        private CheckBox chkNeedsRevision;
        private Label lblFeedbackLength;
        private Button btnDownloadReport;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReviewReportForm));
            this.label1 = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblReviewDate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtReportContent = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFeedback = new System.Windows.Forms.TextBox();
            this.btnSubmitFeedback = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkApprove = new System.Windows.Forms.CheckBox();
            this.chkNeedsRevision = new System.Windows.Forms.CheckBox();
            this.lblFeedbackLength = new System.Windows.Forms.Label();
            this.btnDownloadReport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Name:";
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentName.Location = new System.Drawing.Point(120, 20);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(89, 17);
            this.lblStudentName.TabIndex = 1;
            this.lblStudentName.Text = "Student Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Report Title:";
            // 
            // lblReportTitle
            // 
            this.lblReportTitle.AutoSize = true;
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportTitle.Location = new System.Drawing.Point(110, 45);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(71, 17);
            this.lblReportTitle.TabIndex = 3;
            this.lblReportTitle.Text = "Report Title";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "Review Date:";
            // 
            // lblReviewDate
            // 
            this.lblReviewDate.AutoSize = true;
            this.lblReviewDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReviewDate.Location = new System.Drawing.Point(120, 70);
            this.lblReviewDate.Name = "lblReviewDate";
            this.lblReviewDate.Size = new System.Drawing.Size(38, 17);
            this.lblReviewDate.TabIndex = 5;
            this.lblReviewDate.Text = "Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(20, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 17);
            this.label4.TabIndex = 6;
            this.label4.Text = "Report Content";
            // 
            // txtReportContent
            // 
            this.txtReportContent.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReportContent.Location = new System.Drawing.Point(20, 125);
            this.txtReportContent.Multiline = true;
            this.txtReportContent.Name = "txtReportContent";
            this.txtReportContent.ReadOnly = true;
            this.txtReportContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReportContent.Size = new System.Drawing.Size(560, 150);
            this.txtReportContent.TabIndex = 7;
            this.txtReportContent.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 290);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 17);
            this.label5.TabIndex = 8;
            this.label5.Text = "Supervisor Feedback";
            // 
            // txtFeedback
            // 
            this.txtFeedback.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFeedback.Location = new System.Drawing.Point(20, 310);
            this.txtFeedback.Multiline = true;
            this.txtFeedback.Name = "txtFeedback";
            this.txtFeedback.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFeedback.Size = new System.Drawing.Size(560, 120);
            this.txtFeedback.TabIndex = 0;
            this.txtFeedback.TextChanged += new System.EventHandler(this.txtFeedback_TextChanged);
            // 
            // btnSubmitFeedback
            // 
            this.btnSubmitFeedback.BackColor = System.Drawing.Color.Green;
            this.btnSubmitFeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitFeedback.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitFeedback.ForeColor = System.Drawing.Color.White;
            this.btnSubmitFeedback.Location = new System.Drawing.Point(400, 480);
            this.btnSubmitFeedback.Name = "btnSubmitFeedback";
            this.btnSubmitFeedback.Size = new System.Drawing.Size(85, 35);
            this.btnSubmitFeedback.TabIndex = 3;
            this.btnSubmitFeedback.Text = "Submit";
            this.btnSubmitFeedback.UseVisualStyleBackColor = false;
            this.btnSubmitFeedback.Click += new System.EventHandler(this.btnSubmitFeedback_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(495, 480);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 35);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // chkApprove
            // 
            this.chkApprove.AutoSize = true;
            this.chkApprove.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkApprove.Location = new System.Drawing.Point(20, 440);
            this.chkApprove.Name = "chkApprove";
            this.chkApprove.Size = new System.Drawing.Size(77, 21);
            this.chkApprove.TabIndex = 1;
            this.chkApprove.Text = "Approve";
            this.chkApprove.UseVisualStyleBackColor = true;
            this.chkApprove.CheckedChanged += new System.EventHandler(this.chkApprove_CheckedChanged);
            // 
            // chkNeedsRevision
            // 
            this.chkNeedsRevision.AutoSize = true;
            this.chkNeedsRevision.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkNeedsRevision.Location = new System.Drawing.Point(120, 440);
            this.chkNeedsRevision.Name = "chkNeedsRevision";
            this.chkNeedsRevision.Size = new System.Drawing.Size(118, 21);
            this.chkNeedsRevision.TabIndex = 2;
            this.chkNeedsRevision.Text = "Needs Revision";
            this.chkNeedsRevision.UseVisualStyleBackColor = true;
            this.chkNeedsRevision.CheckedChanged += new System.EventHandler(this.chkNeedsRevision_CheckedChanged);
            // 
            // lblFeedbackLength
            // 
            this.lblFeedbackLength.AutoSize = true;
            this.lblFeedbackLength.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeedbackLength.ForeColor = System.Drawing.Color.Gray;
            this.lblFeedbackLength.Location = new System.Drawing.Point(20, 435);
            this.lblFeedbackLength.Name = "lblFeedbackLength";
            this.lblFeedbackLength.Size = new System.Drawing.Size(95, 13);
            this.lblFeedbackLength.TabIndex = 13;
            this.lblFeedbackLength.Text = "0/1000 characters";
            // 
            // btnDownloadReport
            // 
            this.btnDownloadReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(74)))), ((int)(((byte)(128)))));
            this.btnDownloadReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDownloadReport.ForeColor = System.Drawing.Color.White;
            this.btnDownloadReport.Location = new System.Drawing.Point(480, 95);
            this.btnDownloadReport.Name = "btnDownloadReport";
            this.btnDownloadReport.Size = new System.Drawing.Size(100, 25);
            this.btnDownloadReport.TabIndex = 14;
            this.btnDownloadReport.Text = "Download";
            this.btnDownloadReport.UseVisualStyleBackColor = false;
            this.btnDownloadReport.Click += new System.EventHandler(this.btnDownloadReport_Click);
            // 
            // ReviewReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 530);
            this.Controls.Add(this.btnDownloadReport);
            this.Controls.Add(this.lblFeedbackLength);
            this.Controls.Add(this.chkNeedsRevision);
            this.Controls.Add(this.chkApprove);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmitFeedback);
            this.Controls.Add(this.txtFeedback);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtReportContent);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblReviewDate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblReportTitle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReviewReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Review Student Report";
            this.Load += new System.EventHandler(this.ReviewReportForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}