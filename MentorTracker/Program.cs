using MentorTracker.DutyData;
using Microsoft.VisualBasic.FileIO;

namespace MentorTracker;

static class Program
{
    public const string HistoryFile = "MentorTracker.csv";
    public static List<DutyInfo> DutyHistory = [];

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // load the duty saved data
        if(!File.Exists(HistoryFile))
        {
            var result = MessageBox.Show("MentorTracker.csv file could not be found, create a new file?","Mentor Roulette Tracker", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (result == DialogResult.Yes)
            {
                File.Create(HistoryFile).Close();
            }
            else
            {
                return;
            }
        }
        using (var parser = new TextFieldParser(HistoryFile))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            while (!parser.EndOfData)
            {
                var fields = parser.ReadFields();
                if (fields is null) break;
                DutyHistory.Add(new DutyInfo(fields[0], fields[1] == "True", fields[2] == "True"));
            }
        }
        
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}