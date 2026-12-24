namespace MentorTracker;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        registerDutyButton = new System.Windows.Forms.Button();
        dutyTypeCombo = new System.Windows.Forms.ComboBox();
        dutyNameCombo = new System.Windows.Forms.ComboBox();
        Label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        refilledCheck = new System.Windows.Forms.CheckBox();
        currentDutyLabel = new System.Windows.Forms.Label();
        toolTip1 = new System.Windows.Forms.ToolTip(components);
        cancelButton = new System.Windows.Forms.Button();
        abandonButton = new System.Windows.Forms.Button();
        clearButton = new System.Windows.Forms.Button();
        groupBox1 = new System.Windows.Forms.GroupBox();
        groupBox2 = new System.Windows.Forms.GroupBox();
        groupBox3 = new System.Windows.Forms.GroupBox();
        dutyHistoryGrid = new System.Windows.Forms.DataGridView();
        Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        groupBox4 = new System.Windows.Forms.GroupBox();
        totalClearsLabel = new System.Windows.Forms.Label();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        groupBox3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dutyHistoryGrid).BeginInit();
        groupBox4.SuspendLayout();
        SuspendLayout();
        // 
        // registerDutyButton
        // 
        registerDutyButton.Enabled = false;
        registerDutyButton.Location = new System.Drawing.Point(181, 80);
        registerDutyButton.Name = "registerDutyButton";
        registerDutyButton.Size = new System.Drawing.Size(112, 23);
        registerDutyButton.TabIndex = 3;
        registerDutyButton.Text = "Register Duty";
        toolTip1.SetToolTip(registerDutyButton, "Start tracking the selected duty.");
        registerDutyButton.UseVisualStyleBackColor = true;
        registerDutyButton.Click += registerDutyButton_Click;
        // 
        // dutyTypeCombo
        // 
        dutyTypeCombo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
        dutyTypeCombo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        dutyTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        dutyTypeCombo.FormattingEnabled = true;
        dutyTypeCombo.Items.AddRange(new object[] { "Leveling", "High Level", "Trials", "Main Scenario", "Guildhests", "Alliance Raids", "Normal Raids", "Trials (Extreme)" });
        dutyTypeCombo.Location = new System.Drawing.Point(99, 22);
        dutyTypeCombo.Name = "dutyTypeCombo";
        dutyTypeCombo.Size = new System.Drawing.Size(194, 23);
        dutyTypeCombo.TabIndex = 0;
        dutyTypeCombo.SelectedIndexChanged += dutyTypeCombo_SelectedIndexChanged;
        // 
        // dutyNameCombo
        // 
        dutyNameCombo.DropDownWidth = 240;
        dutyNameCombo.Enabled = false;
        dutyNameCombo.Location = new System.Drawing.Point(99, 51);
        dutyNameCombo.Name = "dutyNameCombo";
        dutyNameCombo.Size = new System.Drawing.Size(194, 23);
        dutyNameCombo.TabIndex = 1;
        dutyNameCombo.SelectedIndexChanged += dutyNameCombo_SelectedIndexChanged;
        dutyNameCombo.TextUpdate += dutyNameCombo_TextUpdate;
        dutyNameCombo.DropDownClosed += dutyNameCombo_DropDownClosed;
        // 
        // Label1
        // 
        Label1.AutoSize = true;
        Label1.Location = new System.Drawing.Point(6, 25);
        Label1.Name = "Label1";
        Label1.Size = new System.Drawing.Size(63, 15);
        Label1.TabIndex = 4;
        Label1.Text = "Duty Type:";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new System.Drawing.Point(6, 54);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(70, 15);
        label2.TabIndex = 5;
        label2.Text = "Duty Name:";
        // 
        // refilledCheck
        // 
        refilledCheck.AutoSize = true;
        refilledCheck.Location = new System.Drawing.Point(99, 83);
        refilledCheck.Name = "refilledCheck";
        refilledCheck.Size = new System.Drawing.Size(70, 19);
        refilledCheck.TabIndex = 2;
        refilledCheck.Text = "Refilled?";
        toolTip1.SetToolTip(refilledCheck, "Did you refill for this duty?");
        refilledCheck.UseVisualStyleBackColor = true;
        // 
        // currentDutyLabel
        // 
        currentDutyLabel.AutoSize = true;
        currentDutyLabel.Location = new System.Drawing.Point(6, 19);
        currentDutyLabel.Name = "currentDutyLabel";
        currentDutyLabel.Size = new System.Drawing.Size(38, 15);
        currentDutyLabel.TabIndex = 7;
        currentDutyLabel.Text = "label3";
        // 
        // toolTip1
        // 
        toolTip1.AutomaticDelay = 100;
        toolTip1.AutoPopDelay = 10000;
        toolTip1.InitialDelay = 100;
        toolTip1.ReshowDelay = 20;
        toolTip1.ShowAlways = true;
        // 
        // cancelButton
        // 
        cancelButton.Enabled = false;
        cancelButton.Location = new System.Drawing.Point(250, 45);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new System.Drawing.Size(116, 23);
        cancelButton.TabIndex = 6;
        cancelButton.Text = "Cancel";
        toolTip1.SetToolTip(cancelButton, "Clear the active duty without saving anything.");
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Click += cancelButton_Click;
        // 
        // abandonButton
        // 
        abandonButton.Enabled = false;
        abandonButton.Location = new System.Drawing.Point(128, 45);
        abandonButton.Name = "abandonButton";
        abandonButton.Size = new System.Drawing.Size(116, 23);
        abandonButton.TabIndex = 5;
        abandonButton.Text = "Abandoned";
        toolTip1.SetToolTip(abandonButton, "Mark this duty as abandoned and save.");
        abandonButton.UseVisualStyleBackColor = true;
        abandonButton.Click += abandonButton_Click;
        // 
        // clearButton
        // 
        clearButton.Enabled = false;
        clearButton.Location = new System.Drawing.Point(6, 45);
        clearButton.Name = "clearButton";
        clearButton.Size = new System.Drawing.Size(116, 23);
        clearButton.TabIndex = 4;
        clearButton.Text = "Cleared";
        toolTip1.SetToolTip(clearButton, "Mark this duty as cleared and save.");
        clearButton.UseVisualStyleBackColor = true;
        clearButton.Click += clearButton_Click;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(dutyTypeCombo);
        groupBox1.Controls.Add(dutyNameCombo);
        groupBox1.Controls.Add(Label1);
        groupBox1.Controls.Add(label2);
        groupBox1.Controls.Add(refilledCheck);
        groupBox1.Controls.Add(registerDutyButton);
        groupBox1.Location = new System.Drawing.Point(12, 12);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(299, 115);
        groupBox1.TabIndex = 8;
        groupBox1.TabStop = false;
        groupBox1.Text = "New Duty";
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(cancelButton);
        groupBox2.Controls.Add(abandonButton);
        groupBox2.Controls.Add(currentDutyLabel);
        groupBox2.Controls.Add(clearButton);
        groupBox2.Location = new System.Drawing.Point(12, 133);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new System.Drawing.Size(496, 79);
        groupBox2.TabIndex = 9;
        groupBox2.TabStop = false;
        groupBox2.Text = "Current Duty";
        // 
        // groupBox3
        // 
        groupBox3.Controls.Add(dutyHistoryGrid);
        groupBox3.Location = new System.Drawing.Point(12, 218);
        groupBox3.Name = "groupBox3";
        groupBox3.Size = new System.Drawing.Size(499, 354);
        groupBox3.TabIndex = 10;
        groupBox3.TabStop = false;
        groupBox3.Text = "Duty History";
        // 
        // dutyHistoryGrid
        // 
        dutyHistoryGrid.AllowUserToAddRows = false;
        dutyHistoryGrid.AllowUserToDeleteRows = false;
        dutyHistoryGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dutyHistoryGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
        dutyHistoryGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        dutyHistoryGrid.Location = new System.Drawing.Point(3, 19);
        dutyHistoryGrid.Name = "dutyHistoryGrid";
        dutyHistoryGrid.ReadOnly = true;
        dutyHistoryGrid.ShowCellErrors = false;
        dutyHistoryGrid.ShowCellToolTips = false;
        dutyHistoryGrid.ShowEditingIcon = false;
        dutyHistoryGrid.ShowRowErrors = false;
        dutyHistoryGrid.Size = new System.Drawing.Size(493, 332);
        dutyHistoryGrid.TabIndex = 0;
        dutyHistoryGrid.TabStop = false;
        dutyHistoryGrid.Text = "dataGridView1";
        // 
        // Column1
        // 
        Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column1.FillWeight = 25F;
        Column1.HeaderText = "#";
        Column1.Name = "Column1";
        Column1.ReadOnly = true;
        Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
        // 
        // Column2
        // 
        Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column2.FillWeight = 150F;
        Column2.HeaderText = "Duty Name";
        Column2.Name = "Column2";
        Column2.ReadOnly = true;
        Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        // 
        // Column3
        // 
        Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column3.FillWeight = 60F;
        Column3.HeaderText = "Refill";
        Column3.Name = "Column3";
        Column3.ReadOnly = true;
        Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
        Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        // 
        // Column4
        // 
        Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column4.FillWeight = 60F;
        Column4.HeaderText = "Clear";
        Column4.Name = "Column4";
        Column4.ReadOnly = true;
        Column4.Resizable = System.Windows.Forms.DataGridViewTriState.False;
        Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
        // 
        // groupBox4
        // 
        groupBox4.Controls.Add(totalClearsLabel);
        groupBox4.Location = new System.Drawing.Point(317, 12);
        groupBox4.Name = "groupBox4";
        groupBox4.Size = new System.Drawing.Size(194, 115);
        groupBox4.TabIndex = 11;
        groupBox4.TabStop = false;
        groupBox4.Text = "Fun Stats";
        // 
        // totalClearsLabel
        // 
        totalClearsLabel.AutoSize = true;
        totalClearsLabel.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        totalClearsLabel.Location = new System.Drawing.Point(6, 17);
        totalClearsLabel.Name = "totalClearsLabel";
        totalClearsLabel.Size = new System.Drawing.Size(49, 15);
        totalClearsLabel.TabIndex = 0;
        totalClearsLabel.Text = "label3";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(523, 584);
        Controls.Add(groupBox4);
        Controls.Add(groupBox3);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        Icon = ((System.Drawing.Icon)resources.GetObject("$this.Icon"));
        MaximizeBox = false;
        SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Mentor Roulette Tracker";
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        groupBox3.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dutyHistoryGrid).EndInit();
        groupBox4.ResumeLayout(false);
        groupBox4.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label totalClearsLabel;

    private System.Windows.Forms.GroupBox groupBox4;

    private System.Windows.Forms.Button cancelButton;

    private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column4;

    private System.Windows.Forms.GroupBox groupBox3;
    private System.Windows.Forms.DataGridView dutyHistoryGrid;

    private System.Windows.Forms.Button clearButton;
    private System.Windows.Forms.Button abandonButton;

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.GroupBox groupBox2;

    private System.Windows.Forms.ToolTip toolTip1;

    private System.Windows.Forms.CheckBox refilledCheck;
    private System.Windows.Forms.Label currentDutyLabel;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox dutyTypeCombo;
    private System.Windows.Forms.ComboBox dutyNameCombo;

    private System.Windows.Forms.Label Label1;
    private System.Windows.Forms.Button registerDutyButton;

    #endregion
}