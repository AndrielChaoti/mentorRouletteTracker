using System.ComponentModel;
using MentorTracker.DutyData;

namespace MentorTracker;

public partial class Form1 : Form
{
    private int _dutySelectedType = -1;
    private DutyInfo? _currentDuty;


    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        currentDutyLabel.Text = "No duty active...";
        UpdateHistoryList();
    }

    private void UpdateHistoryList()
    {
        dutyHistoryGrid.Rows.Clear();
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
        totalClearsLabel.Text = "Total Runs:     " + Program.DutyHistory.Count +
                                "\nClear Rate:     " + $"{Program.DutyHistory.Count(x => x.Cleared) / Program.DutyHistory.Count:P2}" +
                                "\nExtreme Trials: " + Program.DutyHistory.Count(x => DutyAssignments.ExtremeTrials.Contains(x.DutyName)) +
                                "\nGuildhests:     " + Program.DutyHistory.Count(x => DutyAssignments.Guildhests.Contains(x.DutyName)) +
                                "\nMSQ Roulette:   " + Program.DutyHistory.Count(x => DutyAssignments.MainScenario.Contains(x.DutyName)) +
                                "\nAchievement:    " + $"{Program.DutyHistory.Count / 2000d:P}";
    }

    private void registerDutyButton_Click(object sender, EventArgs e)
    {
        // don't try to start an empty duty
        if (dutyNameCombo.Text == string.Empty) return;

        _currentDuty = new DutyInfo(dutyNameCombo.Text, refilledCheck.Checked);
        currentDutyLabel.Text = $"({dutyTypeCombo.Text}) {_currentDuty.DutyName} {(_currentDuty.Refilled ? " (Refilled)" : "")}";
        clearButton.Enabled = true;
        abandonButton.Enabled = true;
        cancelButton.Enabled = true;
        registerDutyButton.Enabled = false;
    }

    private void dutyTypeCombo_SelectedIndexChanged(object sender, EventArgs e)
    {
        _dutySelectedType = dutyTypeCombo.SelectedIndex;
        // populate the name list with the appropriate duties
        dutyNameCombo.Items.Clear();
        dutyNameCombo.Enabled = true;
        switch (_dutySelectedType)
        {
            case 0:
                dutyNameCombo.Items.AddRange(DutyAssignments.Leveling);
                break;
            case 1:
                dutyNameCombo.Items.AddRange(DutyAssignments.HighLevel);
                break;
            case 2:
                dutyNameCombo.Items.AddRange(DutyAssignments.Trials);
                break;
            case 3:
                dutyNameCombo.Items.AddRange(DutyAssignments.MainScenario);
                break;
            case 4:
                dutyNameCombo.Items.AddRange(DutyAssignments.Guildhests);
                break;
            case 5:
                dutyNameCombo.Items.AddRange(DutyAssignments.AllianceRaids);
                break;
            case 6:
                dutyNameCombo.Items.AddRange(DutyAssignments.NormalRaids);
                break;
            case 7:
                dutyNameCombo.Items.AddRange(DutyAssignments.ExtremeTrials);
                break;
            default:
                dutyNameCombo.Enabled = false;
                break;
        }
    }

    private void clearButton_Click(object sender, EventArgs e)
    {
        if (_currentDuty is null) return;
        _currentDuty.MarkCleared();
        Program.DutyHistory.Add(_currentDuty);
        using var w = new StreamWriter(Program.HistoryFile);
        foreach (var line in Program.DutyHistory.Select(duty => $"{duty.DutyName},{duty.Refilled},{duty.Cleared}"))
        {
            w.WriteLine(line);
            w.Flush();
        }

        ResetControls();
    }


    private void abandonButton_Click(object sender, EventArgs e)
    {
        if (_currentDuty is null) return;
        Program.DutyHistory.Add(_currentDuty);
        using var w = new StreamWriter(Program.HistoryFile);
        foreach (var line in Program.DutyHistory.Select(duty => $"{duty.DutyName},{duty.Refilled},{duty.Cleared}"))
        {
            w.WriteLine(line);
            w.Flush();
        }

        ResetControls();
    }

    private void ResetControls()
    {
        _currentDuty = null;
        clearButton.Enabled = false;
        abandonButton.Enabled = false;
        cancelButton.Enabled = false;
        registerDutyButton.Enabled = true;
        currentDutyLabel.Text = "No duty active...";
        UpdateHistoryList();
    }

    private void cancelButton_Click(object sender, EventArgs e)
    {
        ResetControls();
    }

    private void dutyNameCombo_SelectedIndexChanged(object sender, EventArgs e)
    {
        registerDutyButton.Enabled = true;
    }
}