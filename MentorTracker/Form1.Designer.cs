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
        button1 = new System.Windows.Forms.Button();
        comboBox1 = new System.Windows.Forms.ComboBox();
        comboBox2 = new System.Windows.Forms.ComboBox();
        Label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        currentDutyLabel = new System.Windows.Forms.Label();
        toolTip1 = new System.Windows.Forms.ToolTip(components);
        groupBox1 = new System.Windows.Forms.GroupBox();
        groupBox2 = new System.Windows.Forms.GroupBox();
        button3 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        groupBox3 = new System.Windows.Forms.GroupBox();
        dutyHistoryGrid = new System.Windows.Forms.DataGridView();
        Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        groupBox1.SuspendLayout();
        groupBox2.SuspendLayout();
        groupBox3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dutyHistoryGrid).BeginInit();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(306, 80);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(112, 23);
        button1.TabIndex = 1;
        button1.Text = "Register Duty";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Location = new System.Drawing.Point(99, 22);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(319, 23);
        comboBox1.TabIndex = 2;
        comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // comboBox2
        // 
        comboBox2.FormattingEnabled = true;
        comboBox2.Location = new System.Drawing.Point(99, 51);
        comboBox2.Name = "comboBox2";
        comboBox2.Size = new System.Drawing.Size(319, 23);
        comboBox2.TabIndex = 3;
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
        // checkBox1
        // 
        checkBox1.AutoSize = true;
        checkBox1.Location = new System.Drawing.Point(230, 83);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(70, 19);
        checkBox1.TabIndex = 6;
        checkBox1.Text = "Refilled?";
        checkBox1.UseVisualStyleBackColor = true;
        checkBox1.CheckedChanged += checkBox1_CheckedChanged;
        // 
        // currentDutyLabel
        // 
        currentDutyLabel.Location = new System.Drawing.Point(6, 19);
        currentDutyLabel.Name = "currentDutyLabel";
        currentDutyLabel.Size = new System.Drawing.Size(100, 23);
        currentDutyLabel.TabIndex = 7;
        currentDutyLabel.Text = "label3";
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(comboBox1);
        groupBox1.Controls.Add(comboBox2);
        groupBox1.Controls.Add(Label1);
        groupBox1.Controls.Add(label2);
        groupBox1.Controls.Add(checkBox1);
        groupBox1.Controls.Add(button1);
        groupBox1.Location = new System.Drawing.Point(12, 12);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(424, 115);
        groupBox1.TabIndex = 8;
        groupBox1.TabStop = false;
        groupBox1.Text = "New Duty";
        // 
        // groupBox2
        // 
        groupBox2.Controls.Add(button3);
        groupBox2.Controls.Add(currentDutyLabel);
        groupBox2.Controls.Add(button2);
        groupBox2.Location = new System.Drawing.Point(12, 133);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new System.Drawing.Size(424, 79);
        groupBox2.TabIndex = 9;
        groupBox2.TabStop = false;
        groupBox2.Text = "Current Duty";
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(128, 45);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(116, 23);
        button3.TabIndex = 9;
        button3.Text = "Abandoned";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(6, 45);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(116, 23);
        button2.TabIndex = 8;
        button2.Text = "Cleared";
        button2.UseVisualStyleBackColor = true;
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
        dutyHistoryGrid.Text = "dataGridView1";
        // 
        // Column1
        // 
        Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        Column1.FillWeight = 45F;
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
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(523, 584);
        Controls.Add(groupBox3);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Mentor Roulette Tracker";
        TopMost = true;
        Load += Form1_Load;
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        groupBox2.ResumeLayout(false);
        groupBox3.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dutyHistoryGrid).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    private System.Windows.Forms.DataGridViewTextBoxColumn Column4;

    private System.Windows.Forms.GroupBox groupBox3;
    private System.Windows.Forms.DataGridView dutyHistoryGrid;

    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.GroupBox groupBox2;

    private System.Windows.Forms.ToolTip toolTip1;

    private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.Label currentDutyLabel;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.ComboBox comboBox2;

    private System.Windows.Forms.Label Label1;
    private System.Windows.Forms.Button button1;

    #endregion
}