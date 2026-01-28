using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace InternshipTrackerSystem.Forms
{
    partial class StudentEvaluationForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label label1;
        private Label lblStudentName;
        private Label label2;
        private Label lblEvaluationDate;
        private GroupBox grpTechnicalSkills;
        private RadioButton radioTech5;
        private RadioButton radioTech4;
        private RadioButton radioTech3;
        private RadioButton radioTech2;
        private RadioButton radioTech1;
        private GroupBox grpCommunicationSkills;
        private RadioButton radioComm5;
        private RadioButton radioComm4;
        private RadioButton radioComm3;
        private RadioButton radioComm2;
        private RadioButton radioComm1;
        private GroupBox grpPunctuality;
        private RadioButton radioPunct5;
        private RadioButton radioPunct4;
        private RadioButton radioPunct3;
        private RadioButton radioPunct2;
        private RadioButton radioPunct1;
        private GroupBox grpOverallPerformance;
        private RadioButton radioOverall5;
        private RadioButton radioOverall4;
        private RadioButton radioOverall3;
        private RadioButton radioOverall2;
        private RadioButton radioOverall1;
        private Label label3;
        private TextBox txtComments;
        private Button btnSubmit;
        private Button btnCancel;
        private Label lblCommentLength;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentEvaluationForm));
            this.label1 = new System.Windows.Forms.Label();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblEvaluationDate = new System.Windows.Forms.Label();
            this.grpTechnicalSkills = new System.Windows.Forms.GroupBox();
            this.radioTech5 = new System.Windows.Forms.RadioButton();
            this.radioTech4 = new System.Windows.Forms.RadioButton();
            this.radioTech3 = new System.Windows.Forms.RadioButton();
            this.radioTech2 = new System.Windows.Forms.RadioButton();
            this.radioTech1 = new System.Windows.Forms.RadioButton();
            this.grpCommunicationSkills = new System.Windows.Forms.GroupBox();
            this.radioComm5 = new System.Windows.Forms.RadioButton();
            this.radioComm4 = new System.Windows.Forms.RadioButton();
            this.radioComm3 = new System.Windows.Forms.RadioButton();
            this.radioComm2 = new System.Windows.Forms.RadioButton();
            this.radioComm1 = new System.Windows.Forms.RadioButton();
            this.grpPunctuality = new System.Windows.Forms.GroupBox();
            this.radioPunct5 = new System.Windows.Forms.RadioButton();
            this.radioPunct4 = new System.Windows.Forms.RadioButton();
            this.radioPunct3 = new System.Windows.Forms.RadioButton();
            this.radioPunct2 = new System.Windows.Forms.RadioButton();
            this.radioPunct1 = new System.Windows.Forms.RadioButton();
            this.grpOverallPerformance = new System.Windows.Forms.GroupBox();
            this.radioOverall5 = new System.Windows.Forms.RadioButton();
            this.radioOverall4 = new System.Windows.Forms.RadioButton();
            this.radioOverall3 = new System.Windows.Forms.RadioButton();
            this.radioOverall2 = new System.Windows.Forms.RadioButton();
            this.radioOverall1 = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txtComments = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblCommentLength = new System.Windows.Forms.Label();
            this.grpTechnicalSkills.SuspendLayout();
            this.grpCommunicationSkills.SuspendLayout();
            this.grpPunctuality.SuspendLayout();
            this.grpOverallPerformance.SuspendLayout();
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
            this.label2.Size = new System.Drawing.Size(108, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Evaluation Date:";
            // 
            // lblEvaluationDate
            // 
            this.lblEvaluationDate.AutoSize = true;
            this.lblEvaluationDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEvaluationDate.Location = new System.Drawing.Point(130, 45);
            this.lblEvaluationDate.Name = "lblEvaluationDate";
            this.lblEvaluationDate.Size = new System.Drawing.Size(38, 17);
            this.lblEvaluationDate.TabIndex = 3;
            this.lblEvaluationDate.Text = "Date";
            // 
            // grpTechnicalSkills
            // 
            this.grpTechnicalSkills.Controls.Add(this.radioTech5);
            this.grpTechnicalSkills.Controls.Add(this.radioTech4);
            this.grpTechnicalSkills.Controls.Add(this.radioTech3);
            this.grpTechnicalSkills.Controls.Add(this.radioTech2);
            this.grpTechnicalSkills.Controls.Add(this.radioTech1);
            this.grpTechnicalSkills.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTechnicalSkills.Location = new System.Drawing.Point(20, 80);
            this.grpTechnicalSkills.Name = "grpTechnicalSkills";
            this.grpTechnicalSkills.Size = new System.Drawing.Size(300, 60);
            this.grpTechnicalSkills.TabIndex = 0;
            this.grpTechnicalSkills.TabStop = false;
            this.grpTechnicalSkills.Text = "Technical Skills";
            // 
            // radioTech5
            // 
            this.radioTech5.AutoSize = true;
            this.radioTech5.Location = new System.Drawing.Point(240, 25);
            this.radioTech5.Name = "radioTech5";
            this.radioTech5.Size = new System.Drawing.Size(37, 21);
            this.radioTech5.TabIndex = 4;
            this.radioTech5.TabStop = true;
            this.radioTech5.Tag = "5";
            this.radioTech5.Text = "5";
            this.radioTech5.UseVisualStyleBackColor = true;
            this.radioTech5.CheckedChanged += new System.EventHandler(this.TechnicalSkill_CheckedChanged);
            // 
            // radioTech4
            // 
            this.radioTech4.AutoSize = true;
            this.radioTech4.Location = new System.Drawing.Point(180, 25);
            this.radioTech4.Name = "radioTech4";
            this.radioTech4.Size = new System.Drawing.Size(37, 21);
            this.radioTech4.TabIndex = 3;
            this.radioTech4.TabStop = true;
            this.radioTech4.Tag = "4";
            this.radioTech4.Text = "4";
            this.radioTech4.UseVisualStyleBackColor = true;
            this.radioTech4.CheckedChanged += new System.EventHandler(this.TechnicalSkill_CheckedChanged);
            // 
            // radioTech3
            // 
            this.radioTech3.AutoSize = true;
            this.radioTech3.Location = new System.Drawing.Point(120, 25);
            this.radioTech3.Name = "radioTech3";
            this.radioTech3.Size = new System.Drawing.Size(37, 21);
            this.radioTech3.TabIndex = 2;
            this.radioTech3.TabStop = true;
            this.radioTech3.Tag = "3";
            this.radioTech3.Text = "3";
            this.radioTech3.UseVisualStyleBackColor = true;
            this.radioTech3.CheckedChanged += new System.EventHandler(this.TechnicalSkill_CheckedChanged);
            // 
            // radioTech2
            // 
            this.radioTech2.AutoSize = true;
            this.radioTech2.Location = new System.Drawing.Point(60, 25);
            this.radioTech2.Name = "radioTech2";
            this.radioTech2.Size = new System.Drawing.Size(37, 21);
            this.radioTech2.TabIndex = 1;
            this.radioTech2.TabStop = true;
            this.radioTech2.Tag = "2";
            this.radioTech2.Text = "2";
            this.radioTech2.UseVisualStyleBackColor = true;
            this.radioTech2.CheckedChanged += new System.EventHandler(this.TechnicalSkill_CheckedChanged);
            // 
            // radioTech1
            // 
            this.radioTech1.AutoSize = true;
            this.radioTech1.Location = new System.Drawing.Point(10, 25);
            this.radioTech1.Name = "radioTech1";
            this.radioTech1.Size = new System.Drawing.Size(37, 21);
            this.radioTech1.TabIndex = 0;
            this.radioTech1.TabStop = true;
            this.radioTech1.Tag = "1";
            this.radioTech1.Text = "1";
            this.radioTech1.UseVisualStyleBackColor = true;
            this.radioTech1.CheckedChanged += new System.EventHandler(this.TechnicalSkill_CheckedChanged);
            // 
            // grpCommunicationSkills
            // 
            this.grpCommunicationSkills.Controls.Add(this.radioComm5);
            this.grpCommunicationSkills.Controls.Add(this.radioComm4);
            this.grpCommunicationSkills.Controls.Add(this.radioComm3);
            this.grpCommunicationSkills.Controls.Add(this.radioComm2);
            this.grpCommunicationSkills.Controls.Add(this.radioComm1);
            this.grpCommunicationSkills.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCommunicationSkills.Location = new System.Drawing.Point(20, 150);
            this.grpCommunicationSkills.Name = "grpCommunicationSkills";
            this.grpCommunicationSkills.Size = new System.Drawing.Size(300, 60);
            this.grpCommunicationSkills.TabIndex = 1;
            this.grpCommunicationSkills.TabStop = false;
            this.grpCommunicationSkills.Text = "Communication Skills";
            // 
            // radioComm5
            // 
            this.radioComm5.AutoSize = true;
            this.radioComm5.Location = new System.Drawing.Point(240, 25);
            this.radioComm5.Name = "radioComm5";
            this.radioComm5.Size = new System.Drawing.Size(37, 21);
            this.radioComm5.TabIndex = 4;
            this.radioComm5.TabStop = true;
            this.radioComm5.Tag = "5";
            this.radioComm5.Text = "5";
            this.radioComm5.UseVisualStyleBackColor = true;
            this.radioComm5.CheckedChanged += new System.EventHandler(this.CommunicationSkill_CheckedChanged);
            // 
            // radioComm4
            // 
            this.radioComm4.AutoSize = true;
            this.radioComm4.Location = new System.Drawing.Point(180, 25);
            this.radioComm4.Name = "radioComm4";
            this.radioComm4.Size = new System.Drawing.Size(37, 21);
            this.radioComm4.TabIndex = 3;
            this.radioComm4.TabStop = true;
            this.radioComm4.Tag = "4";
            this.radioComm4.Text = "4";
            this.radioComm4.UseVisualStyleBackColor = true;
            this.radioComm4.CheckedChanged += new System.EventHandler(this.CommunicationSkill_CheckedChanged);
            // 
            // radioComm3
            // 
            this.radioComm3.AutoSize = true;
            this.radioComm3.Location = new System.Drawing.Point(120, 25);
            this.radioComm3.Name = "radioComm3";
            this.radioComm3.Size = new System.Drawing.Size(37, 21);
            this.radioComm3.TabIndex = 2;
            this.radioComm3.TabStop = true;
            this.radioComm3.Tag = "3";
            this.radioComm3.Text = "3";
            this.radioComm3.UseVisualStyleBackColor = true;
            this.radioComm3.CheckedChanged += new System.EventHandler(this.CommunicationSkill_CheckedChanged);
            // 
            // radioComm2
            // 
            this.radioComm2.AutoSize = true;
            this.radioComm2.Location = new System.Drawing.Point(60, 25);
            this.radioComm2.Name = "radioComm2";
            this.radioComm2.Size = new System.Drawing.Size(37, 21);
            this.radioComm2.TabIndex = 1;
            this.radioComm2.TabStop = true;
            this.radioComm2.Tag = "2";
            this.radioComm2.Text = "2";
            this.radioComm2.UseVisualStyleBackColor = true;
            this.radioComm2.CheckedChanged += new System.EventHandler(this.CommunicationSkill_CheckedChanged);
            // 
            // radioComm1
            // 
            this.radioComm1.AutoSize = true;
            this.radioComm1.Location = new System.Drawing.Point(10, 25);
            this.radioComm1.Name = "radioComm1";
            this.radioComm1.Size = new System.Drawing.Size(37, 21);
            this.radioComm1.TabIndex = 0;
            this.radioComm1.TabStop = true;
            this.radioComm1.Tag = "1";
            this.radioComm1.Text = "1";
            this.radioComm1.UseVisualStyleBackColor = true;
            this.radioComm1.CheckedChanged += new System.EventHandler(this.CommunicationSkill_CheckedChanged);
            // 
            // grpPunctuality
            // 
            this.grpPunctuality.Controls.Add(this.radioPunct5);
            this.grpPunctuality.Controls.Add(this.radioPunct4);
            this.grpPunctuality.Controls.Add(this.radioPunct3);
            this.grpPunctuality.Controls.Add(this.radioPunct2);
            this.grpPunctuality.Controls.Add(this.radioPunct1);
            this.grpPunctuality.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPunctuality.Location = new System.Drawing.Point(20, 220);
            this.grpPunctuality.Name = "grpPunctuality";
            this.grpPunctuality.Size = new System.Drawing.Size(300, 60);
            this.grpPunctuality.TabIndex = 2;
            this.grpPunctuality.TabStop = false;
            this.grpPunctuality.Text = "Punctuality & Attendance";
            // 
            // radioPunct5
            // 
            this.radioPunct5.AutoSize = true;
            this.radioPunct5.Location = new System.Drawing.Point(240, 25);
            this.radioPunct5.Name = "radioPunct5";
            this.radioPunct5.Size = new System.Drawing.Size(37, 21);
            this.radioPunct5.TabIndex = 4;
            this.radioPunct5.TabStop = true;
            this.radioPunct5.Tag = "5";
            this.radioPunct5.Text = "5";
            this.radioPunct5.UseVisualStyleBackColor = true;
            this.radioPunct5.CheckedChanged += new System.EventHandler(this.Punctuality_CheckedChanged);
            // 
            // radioPunct4
            // 
            this.radioPunct4.AutoSize = true;
            this.radioPunct4.Location = new System.Drawing.Point(180, 25);
            this.radioPunct4.Name = "radioPunct4";
            this.radioPunct4.Size = new System.Drawing.Size(37, 21);
            this.radioPunct4.TabIndex = 3;
            this.radioPunct4.TabStop = true;
            this.radioPunct4.Tag = "4";
            this.radioPunct4.Text = "4";
            this.radioPunct4.UseVisualStyleBackColor = true;
            this.radioPunct4.CheckedChanged += new System.EventHandler(this.Punctuality_CheckedChanged);
            // 
            // radioPunct3
            // 
            this.radioPunct3.AutoSize = true;
            this.radioPunct3.Location = new System.Drawing.Point(120, 25);
            this.radioPunct3.Name = "radioPunct3";
            this.radioPunct3.Size = new System.Drawing.Size(37, 21);
            this.radioPunct3.TabIndex = 2;
            this.radioPunct3.TabStop = true;
            this.radioPunct3.Tag = "3";
            this.radioPunct3.Text = "3";
            this.radioPunct3.UseVisualStyleBackColor = true;
            this.radioPunct3.CheckedChanged += new System.EventHandler(this.Punctuality_CheckedChanged);
            // 
            // radioPunct2
            // 
            this.radioPunct2.AutoSize = true;
            this.radioPunct2.Location = new System.Drawing.Point(60, 25);
            this.radioPunct2.Name = "radioPunct2";
            this.radioPunct2.Size = new System.Drawing.Size(37, 21);
            this.radioPunct2.TabIndex = 1;
            this.radioPunct2.TabStop = true;
            this.radioPunct2.Tag = "2";
            this.radioPunct2.Text = "2";
            this.radioPunct2.UseVisualStyleBackColor = true;
            this.radioPunct2.CheckedChanged += new System.EventHandler(this.Punctuality_CheckedChanged);
            // 
            // radioPunct1
            // 
            this.radioPunct1.AutoSize = true;
            this.radioPunct1.Location = new System.Drawing.Point(10, 25);
            this.radioPunct1.Name = "radioPunct1";
            this.radioPunct1.Size = new System.Drawing.Size(37, 21);
            this.radioPunct1.TabIndex = 0;
            this.radioPunct1.TabStop = true;
            this.radioPunct1.Tag = "1";
            this.radioPunct1.Text = "1";
            this.radioPunct1.UseVisualStyleBackColor = true;
            this.radioPunct1.CheckedChanged += new System.EventHandler(this.Punctuality_CheckedChanged);
            // 
            // grpOverallPerformance
            // 
            this.grpOverallPerformance.Controls.Add(this.radioOverall5);
            this.grpOverallPerformance.Controls.Add(this.radioOverall4);
            this.grpOverallPerformance.Controls.Add(this.radioOverall3);
            this.grpOverallPerformance.Controls.Add(this.radioOverall2);
            this.grpOverallPerformance.Controls.Add(this.radioOverall1);
            this.grpOverallPerformance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpOverallPerformance.Location = new System.Drawing.Point(20, 290);
            this.grpOverallPerformance.Name = "grpOverallPerformance";
            this.grpOverallPerformance.Size = new System.Drawing.Size(300, 60);
            this.grpOverallPerformance.TabIndex = 3;
            this.grpOverallPerformance.TabStop = false;
            this.grpOverallPerformance.Text = "Overall Performance";
            // 
            // radioOverall5
            // 
            this.radioOverall5.AutoSize = true;
            this.radioOverall5.Location = new System.Drawing.Point(240, 25);
            this.radioOverall5.Name = "radioOverall5";
            this.radioOverall5.Size = new System.Drawing.Size(37, 21);
            this.radioOverall5.TabIndex = 4;
            this.radioOverall5.TabStop = true;
            this.radioOverall5.Tag = "5";
            this.radioOverall5.Text = "5";
            this.radioOverall5.UseVisualStyleBackColor = true;
            // 
            // radioOverall4
            // 
            this.radioOverall4.AutoSize = true;
            this.radioOverall4.Location = new System.Drawing.Point(180, 25);
            this.radioOverall4.Name = "radioOverall4";
            this.radioOverall4.Size = new System.Drawing.Size(37, 21);
            this.radioOverall4.TabIndex = 3;
            this.radioOverall4.TabStop = true;
            this.radioOverall4.Tag = "4";
            this.radioOverall4.Text = "4";
            this.radioOverall4.UseVisualStyleBackColor = true;
            // 
            // radioOverall3
            // 
            this.radioOverall3.AutoSize = true;
            this.radioOverall3.Location = new System.Drawing.Point(120, 25);
            this.radioOverall3.Name = "radioOverall3";
            this.radioOverall3.Size = new System.Drawing.Size(37, 21);
            this.radioOverall3.TabIndex = 2;
            this.radioOverall3.TabStop = true;
            this.radioOverall3.Tag = "3";
            this.radioOverall3.Text = "3";
            this.radioOverall3.UseVisualStyleBackColor = true;
            // 
            // radioOverall2
            // 
            this.radioOverall2.AutoSize = true;
            this.radioOverall2.Location = new System.Drawing.Point(60, 25);
            this.radioOverall2.Name = "radioOverall2";
            this.radioOverall2.Size = new System.Drawing.Size(37, 21);
            this.radioOverall2.TabIndex = 1;
            this.radioOverall2.TabStop = true;
            this.radioOverall2.Tag = "2";
            this.radioOverall2.Text = "2";
            this.radioOverall2.UseVisualStyleBackColor = true;
            // 
            // radioOverall1
            // 
            this.radioOverall1.AutoSize = true;
            this.radioOverall1.Location = new System.Drawing.Point(10, 25);
            this.radioOverall1.Name = "radioOverall1";
            this.radioOverall1.Size = new System.Drawing.Size(37, 21);
            this.radioOverall1.TabIndex = 0;
            this.radioOverall1.TabStop = true;
            this.radioOverall1.Tag = "1";
            this.radioOverall1.Text = "1";
            this.radioOverall1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 370);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 17);
            this.label3.TabIndex = 8;
            this.label3.Text = "Comments:";
            // 
            // txtComments
            // 
            this.txtComments.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComments.Location = new System.Drawing.Point(20, 390);
            this.txtComments.Multiline = true;
            this.txtComments.Name = "txtComments";
            this.txtComments.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComments.Size = new System.Drawing.Size(560, 100);
            this.txtComments.TabIndex = 4;
            this.txtComments.TextChanged += new System.EventHandler(this.txtComments_TextChanged);
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.Green;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(400, 510);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(85, 35);
            this.btnSubmit.TabIndex = 5;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(495, 510);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 35);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblCommentLength
            // 
            this.lblCommentLength.AutoSize = true;
            this.lblCommentLength.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCommentLength.ForeColor = System.Drawing.Color.Gray;
            this.lblCommentLength.Location = new System.Drawing.Point(20, 495);
            this.lblCommentLength.Name = "lblCommentLength";
            this.lblCommentLength.Size = new System.Drawing.Size(83, 13);
            this.lblCommentLength.TabIndex = 11;
            this.lblCommentLength.Text = "0/500 characters";
            // 
            // StudentEvaluationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(600, 560);
            this.Controls.Add(this.lblCommentLength);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.txtComments);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.grpOverallPerformance);
            this.Controls.Add(this.grpPunctuality);
            this.Controls.Add(this.grpCommunicationSkills);
            this.Controls.Add(this.grpTechnicalSkills);
            this.Controls.Add(this.lblEvaluationDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "StudentEvaluationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Student Evaluation";
            this.Load += new System.EventHandler(this.StudentEvaluationForm_Load);
            this.grpTechnicalSkills.ResumeLayout(false);
            this.grpTechnicalSkills.PerformLayout();
            this.grpCommunicationSkills.ResumeLayout(false);
            this.grpCommunicationSkills.PerformLayout();
            this.grpPunctuality.ResumeLayout(false);
            this.grpPunctuality.PerformLayout();
            this.grpOverallPerformance.ResumeLayout(false);
            this.grpOverallPerformance.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
