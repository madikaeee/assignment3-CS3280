namespace assignment3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            resetBtn = new Button();
            countsBox = new GroupBox();
            invalid_input2 = new Label();
            invalid_input1 = new Label();
            numAssignTxt = new TextBox();
            studentNumTxt = new TextBox();
            submitCountsBtn = new Button();
            numAssignLbl = new Label();
            numStudentLbl = new Label();
            navigateBox = new GroupBox();
            lastBtn = new Button();
            nextBtn = new Button();
            previousBtn = new Button();
            firstStudentBtn = new Button();
            studentInfoBox = new GroupBox();
            nameTxt = new TextBox();
            nameLbl = new Label();
            saveNameBtn = new Button();
            studentInfoBox2 = new GroupBox();
            invalid_input4 = new Label();
            invalid_input3 = new Label();
            scoreTxt = new TextBox();
            assignmentNumTxt = new TextBox();
            assignmentScoreLbl = new Label();
            numAssignmentLbl = new Label();
            saveScoreBtn = new Button();
            displayBtn = new Button();
            statsBox = new RichTextBox();
            countsBox.SuspendLayout();
            navigateBox.SuspendLayout();
            studentInfoBox.SuspendLayout();
            studentInfoBox2.SuspendLayout();
            SuspendLayout();
            // 
            // resetBtn
            // 
            resetBtn.Location = new Point(744, 110);
            resetBtn.Name = "resetBtn";
            resetBtn.Size = new Size(160, 71);
            resetBtn.TabIndex = 0;
            resetBtn.Text = "Reset Scores";
            resetBtn.UseVisualStyleBackColor = true;
            resetBtn.Click += resetBtn_Click;
            // 
            // countsBox
            // 
            countsBox.Controls.Add(invalid_input2);
            countsBox.Controls.Add(invalid_input1);
            countsBox.Controls.Add(numAssignTxt);
            countsBox.Controls.Add(studentNumTxt);
            countsBox.Controls.Add(submitCountsBtn);
            countsBox.Controls.Add(numAssignLbl);
            countsBox.Controls.Add(numStudentLbl);
            countsBox.Location = new Point(74, 50);
            countsBox.Name = "countsBox";
            countsBox.Size = new Size(507, 179);
            countsBox.TabIndex = 1;
            countsBox.TabStop = false;
            countsBox.Text = "Counts";
            // 
            // invalid_input2
            // 
            invalid_input2.AutoSize = true;
            invalid_input2.Location = new Point(275, 77);
            invalid_input2.Name = "invalid_input2";
            invalid_input2.Size = new Size(0, 25);
            invalid_input2.TabIndex = 8;
            // 
            // invalid_input1
            // 
            invalid_input1.AutoSize = true;
            invalid_input1.Location = new Point(275, 15);
            invalid_input1.Name = "invalid_input1";
            invalid_input1.Size = new Size(0, 25);
            invalid_input1.TabIndex = 7;
            // 
            // numAssignTxt
            // 
            numAssignTxt.Location = new Point(265, 100);
            numAssignTxt.Name = "numAssignTxt";
            numAssignTxt.Size = new Size(84, 31);
            numAssignTxt.TabIndex = 6;
            numAssignTxt.TextChanged += numAssignTxt_TextChanged;
            // 
            // studentNumTxt
            // 
            studentNumTxt.Location = new Point(265, 43);
            studentNumTxt.Name = "studentNumTxt";
            studentNumTxt.Size = new Size(84, 31);
            studentNumTxt.TabIndex = 5;
            studentNumTxt.TextChanged += studentNumTxt_TextChanged;
            // 
            // submitCountsBtn
            // 
            submitCountsBtn.Enabled = false;
            submitCountsBtn.Location = new Point(374, 54);
            submitCountsBtn.Name = "submitCountsBtn";
            submitCountsBtn.Size = new Size(127, 60);
            submitCountsBtn.TabIndex = 4;
            submitCountsBtn.Text = "Submit Counts";
            submitCountsBtn.UseVisualStyleBackColor = true;
            submitCountsBtn.Click += submitCountsBtn_Click;
            // 
            // numAssignLbl
            // 
            numAssignLbl.AutoSize = true;
            numAssignLbl.Location = new Point(0, 103);
            numAssignLbl.Name = "numAssignLbl";
            numAssignLbl.Size = new Size(207, 25);
            numAssignLbl.TabIndex = 3;
            numAssignLbl.Text = "Number of assignments:";
            // 
            // numStudentLbl
            // 
            numStudentLbl.AutoSize = true;
            numStudentLbl.Location = new Point(53, 49);
            numStudentLbl.Name = "numStudentLbl";
            numStudentLbl.Size = new Size(176, 25);
            numStudentLbl.TabIndex = 2;
            numStudentLbl.Text = "Number of students:";
            // 
            // navigateBox
            // 
            navigateBox.Controls.Add(lastBtn);
            navigateBox.Controls.Add(nextBtn);
            navigateBox.Controls.Add(previousBtn);
            navigateBox.Controls.Add(firstStudentBtn);
            navigateBox.Location = new Point(74, 282);
            navigateBox.Name = "navigateBox";
            navigateBox.Size = new Size(932, 113);
            navigateBox.TabIndex = 2;
            navigateBox.TabStop = false;
            navigateBox.Text = "Navigate";
            navigateBox.Enter += navigateBox_Enter;
            // 
            // lastBtn
            // 
            lastBtn.Enabled = false;
            lastBtn.Location = new Point(702, 48);
            lastBtn.Name = "lastBtn";
            lastBtn.Size = new Size(208, 33);
            lastBtn.TabIndex = 8;
            lastBtn.Text = "Last Student>>";
            lastBtn.UseVisualStyleBackColor = true;
            lastBtn.Click += lastBtn_Click;
            // 
            // nextBtn
            // 
            nextBtn.Enabled = false;
            nextBtn.Location = new Point(476, 48);
            nextBtn.Name = "nextBtn";
            nextBtn.Size = new Size(208, 33);
            nextBtn.TabIndex = 7;
            nextBtn.Text = "Next Student>";
            nextBtn.UseVisualStyleBackColor = true;
            nextBtn.Click += nextBtn_Click;
            // 
            // previousBtn
            // 
            previousBtn.Enabled = false;
            previousBtn.Location = new Point(250, 48);
            previousBtn.Name = "previousBtn";
            previousBtn.Size = new Size(208, 33);
            previousBtn.TabIndex = 6;
            previousBtn.Text = "<Previous Student";
            previousBtn.UseVisualStyleBackColor = true;
            previousBtn.Click += previousBtn_Click;
            // 
            // firstStudentBtn
            // 
            firstStudentBtn.Enabled = false;
            firstStudentBtn.Location = new Point(21, 48);
            firstStudentBtn.Name = "firstStudentBtn";
            firstStudentBtn.Size = new Size(208, 33);
            firstStudentBtn.TabIndex = 5;
            firstStudentBtn.Text = "<<First Student";
            firstStudentBtn.UseVisualStyleBackColor = true;
            firstStudentBtn.Click += firstStudentBtn_Click;
            // 
            // studentInfoBox
            // 
            studentInfoBox.Controls.Add(nameTxt);
            studentInfoBox.Controls.Add(nameLbl);
            studentInfoBox.Controls.Add(saveNameBtn);
            studentInfoBox.Location = new Point(74, 435);
            studentInfoBox.Name = "studentInfoBox";
            studentInfoBox.Size = new Size(820, 113);
            studentInfoBox.TabIndex = 3;
            studentInfoBox.TabStop = false;
            studentInfoBox.Text = "Student Info";
            // 
            // nameTxt
            // 
            nameTxt.Location = new Point(205, 51);
            nameTxt.Name = "nameTxt";
            nameTxt.Size = new Size(362, 31);
            nameTxt.TabIndex = 7;
            // 
            // nameLbl
            // 
            nameLbl.AutoSize = true;
            nameLbl.Location = new Point(22, 51);
            nameLbl.Name = "nameLbl";
            nameLbl.Size = new Size(155, 25);
            nameLbl.TabIndex = 4;
            nameLbl.Text = "Student #1 Name:";
            // 
            // saveNameBtn
            // 
            saveNameBtn.Enabled = false;
            saveNameBtn.Location = new Point(646, 38);
            saveNameBtn.Name = "saveNameBtn";
            saveNameBtn.Size = new Size(148, 44);
            saveNameBtn.TabIndex = 1;
            saveNameBtn.Text = "Save Name";
            saveNameBtn.UseVisualStyleBackColor = true;
            saveNameBtn.Click += saveNameBtn_Click;
            // 
            // studentInfoBox2
            // 
            studentInfoBox2.Controls.Add(invalid_input4);
            studentInfoBox2.Controls.Add(invalid_input3);
            studentInfoBox2.Controls.Add(scoreTxt);
            studentInfoBox2.Controls.Add(assignmentNumTxt);
            studentInfoBox2.Controls.Add(assignmentScoreLbl);
            studentInfoBox2.Controls.Add(numAssignmentLbl);
            studentInfoBox2.Controls.Add(saveScoreBtn);
            studentInfoBox2.Location = new Point(74, 576);
            studentInfoBox2.Name = "studentInfoBox2";
            studentInfoBox2.Size = new Size(820, 159);
            studentInfoBox2.TabIndex = 4;
            studentInfoBox2.TabStop = false;
            studentInfoBox2.Text = "Student Info";
            // 
            // invalid_input4
            // 
            invalid_input4.AutoSize = true;
            invalid_input4.Location = new Point(448, 104);
            invalid_input4.Name = "invalid_input4";
            invalid_input4.Size = new Size(0, 25);
            invalid_input4.TabIndex = 9;
            // 
            // invalid_input3
            // 
            invalid_input3.AutoSize = true;
            invalid_input3.Location = new Point(448, 56);
            invalid_input3.Name = "invalid_input3";
            invalid_input3.Size = new Size(0, 25);
            invalid_input3.TabIndex = 8;
            // 
            // scoreTxt
            // 
            scoreTxt.Location = new Point(332, 98);
            scoreTxt.Name = "scoreTxt";
            scoreTxt.Size = new Size(84, 31);
            scoreTxt.TabIndex = 7;
            scoreTxt.TextChanged += scoreTxt_TextChanged;
            // 
            // assignmentNumTxt
            // 
            assignmentNumTxt.Location = new Point(332, 46);
            assignmentNumTxt.Name = "assignmentNumTxt";
            assignmentNumTxt.Size = new Size(84, 31);
            assignmentNumTxt.TabIndex = 6;
            assignmentNumTxt.TextChanged += assignmentNumTxt_TextChanged;
            // 
            // assignmentScoreLbl
            // 
            assignmentScoreLbl.AutoSize = true;
            assignmentScoreLbl.Location = new Point(121, 98);
            assignmentScoreLbl.Name = "assignmentScoreLbl";
            assignmentScoreLbl.Size = new Size(168, 25);
            assignmentScoreLbl.TabIndex = 4;
            assignmentScoreLbl.Text = "Assignement Score:";
            // 
            // numAssignmentLbl
            // 
            numAssignmentLbl.AutoSize = true;
            numAssignmentLbl.Location = new Point(22, 46);
            numAssignmentLbl.Name = "numAssignmentLbl";
            numAssignmentLbl.Size = new Size(221, 25);
            numAssignmentLbl.TabIndex = 3;
            numAssignmentLbl.Text = "Enter Assignment Number";
            // 
            // saveScoreBtn
            // 
            saveScoreBtn.Enabled = false;
            saveScoreBtn.Location = new Point(646, 46);
            saveScoreBtn.Name = "saveScoreBtn";
            saveScoreBtn.Size = new Size(148, 44);
            saveScoreBtn.TabIndex = 2;
            saveScoreBtn.Text = "Save Score";
            saveScoreBtn.UseVisualStyleBackColor = true;
            saveScoreBtn.Click += saveScoreBtn_Click;
            // 
            // displayBtn
            // 
            displayBtn.Enabled = false;
            displayBtn.Location = new Point(421, 757);
            displayBtn.Name = "displayBtn";
            displayBtn.Size = new Size(160, 55);
            displayBtn.TabIndex = 5;
            displayBtn.Text = "Display Scores";
            displayBtn.UseVisualStyleBackColor = true;
            displayBtn.Click += displayBtn_Click;
            // 
            // statsBox
            // 
            statsBox.Location = new Point(12, 833);
            statsBox.Name = "statsBox";
            statsBox.Size = new Size(746, 147);
            statsBox.TabIndex = 6;
            statsBox.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 1055);
            Controls.Add(statsBox);
            Controls.Add(displayBtn);
            Controls.Add(studentInfoBox2);
            Controls.Add(studentInfoBox);
            Controls.Add(navigateBox);
            Controls.Add(countsBox);
            Controls.Add(resetBtn);
            Name = "Form1";
            Text = "Form1";
            countsBox.ResumeLayout(false);
            countsBox.PerformLayout();
            navigateBox.ResumeLayout(false);
            studentInfoBox.ResumeLayout(false);
            studentInfoBox.PerformLayout();
            studentInfoBox2.ResumeLayout(false);
            studentInfoBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button resetBtn;
        private GroupBox countsBox;
        private Label numAssignLbl;
        private Label numStudentLbl;
        private TextBox numAssignTxt;
        private TextBox studentNumTxt;
        private Button submitCountsBtn;
        private GroupBox navigateBox;
        private GroupBox studentInfoBox;
        private GroupBox studentInfoBox2;
        private Button displayBtn;
        private Button saveNameBtn;
        private Label numAssignmentLbl;
        private Button saveScoreBtn;
        private TextBox scoreTxt;
        private TextBox assignmentNumTxt;
        private Label assignmentScoreLbl;
        private Button firstStudentBtn;
        private Button lastBtn;
        private Button nextBtn;
        private Button previousBtn;
        private TextBox nameTxt;
        private Label nameLbl;
        private RichTextBox statsBox;
        private Label invalid_input2;
        private Label invalid_input1;
        private Label invalid_input4;
        private Label invalid_input3;
    }
}
