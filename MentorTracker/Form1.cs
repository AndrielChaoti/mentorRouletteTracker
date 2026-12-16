using System.ComponentModel;
using System.Security.Cryptography;
using Microsoft.VisualBasic.FileIO;

namespace MentorTracker;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }
    

    private void Form1_Load(object sender, EventArgs e)
    {
        currentDutyLabel.Text = "No Duty active...";
        var counter = 0;
        foreach (var duty in Program.DutyHistory)
        {
            counter++;
            var row = dutyHistoryGrid.Rows.Add();
            dutyHistoryGrid.Rows[row].Cells[0].Value = counter;
            dutyHistoryGrid.Rows[row].Cells[1].Value = duty.DutyName;
            dutyHistoryGrid.Rows[row].Cells[2].Value = duty.Refilled;
            dutyHistoryGrid.Rows[row].Cells[3].Value = duty.Cleared;
        }
        // sort the list to show the most recently saved duty at the top
        dutyHistoryGrid.Sort(dutyHistoryGrid.Columns[0], ListSortDirection.Descending);
    }
    
    private void button1_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        throw new System.NotImplementedException();
    }

}