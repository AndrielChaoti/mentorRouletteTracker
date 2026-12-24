using System.ComponentModel;
using MentorTracker.DutyData;

namespace MentorTracker;

public partial class Form1 : Form
{
    private int _dutySelectedType = -1;
    private DutyInfo? _currentDuty;
    private object[]? _dutyNameCache;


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
        // make sure a real duty is selected
        if (!_dutyNameCache.Contains(dutyNameCombo.Text))
        {
            MessageBox.Show($"Duty {dutyNameCombo.Text} not found!", "Invalid Duty",  MessageBoxButtons.OK);
            dutyNameCombo.Text = string.Empty;
            dutyNameCombo.SelectedIndex = -1;
            return;
        }
        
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
        dutyNameCombo.DataSource = null;
        dutyNameCombo.Enabled = true;
        switch (_dutySelectedType)
        {
            case 0:
                _dutyNameCache = DutyAssignments.Leveling;
                break;
            case 1:
                _dutyNameCache = DutyAssignments.HighLevel;
                break;
            case 2:
                _dutyNameCache = DutyAssignments.Trials;
                break;
            case 3:
                _dutyNameCache = DutyAssignments.MainScenario;
                break;
            case 4:
                _dutyNameCache = DutyAssignments.Guildhests;
                break;
            case 5:
                _dutyNameCache = DutyAssignments.AllianceRaids;
                break;
            case 6:
                _dutyNameCache = DutyAssignments.NormalRaids;
                break;
            case 7:
                _dutyNameCache = DutyAssignments.ExtremeTrials;
                break;
            default:
                _dutyNameCache = null;
                dutyNameCombo.Enabled = false;
                break;
        }

        if (_dutyNameCache is null) return;
        dutyNameCombo.DataSource = _dutyNameCache;
        dutyNameCombo.SelectedIndex = -1;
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

    private void dutyNameCombo_TextUpdate(object sender, EventArgs e)
    {
        if (_dutyNameCache is null) return;
        var searchText = dutyNameCombo.Text;
        if (string.IsNullOrWhiteSpace(searchText))
        {
            dutyNameCombo.DataSource = _dutyNameCache;
            dutyNameCombo.SelectedIndex = -1;
        }
        else
        {
            var localCache = _dutyNameCache.Where(x => x.ToString().Contains(searchText, StringComparison.CurrentCultureIgnoreCase)).ToArray();

            // update the combo box
            dutyNameCombo.DataSource = localCache;
            dutyNameCombo.DroppedDown = true;
            dutyNameCombo.Cursor = Cursors.Default;

            // force text to match the filter
            dutyNameCombo.Text = searchText;

            // move cursor to end
            dutyNameCombo.SelectionStart = searchText.Length;
            dutyNameCombo.SelectionLength = 0;
        }
    }

    private void dutyNameCombo_DropDownClosed(object sender, EventArgs e)
    {
        if (dutyNameCombo.Items.Count != 0) return;
        // reset the combo box if we closed it with no results, prevents a crash
        dutyNameCombo.DataSource = _dutyNameCache;
        dutyNameCombo.Text = string.Empty;
        dutyNameCombo.SelectedIndex = -1;
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_currentDuty is null) return;
        var result = MessageBox.Show("You have a duty currently active. Do you want to save it first?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (result == DialogResult.Yes)
            e.Cancel = true;
    }
}