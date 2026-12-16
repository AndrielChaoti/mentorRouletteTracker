using Microsoft.VisualBasic.FileIO;

namespace MentorTracker;

static class Program
{
    public static List<DutyInfo> DutyHistory = [];

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // load the duty saved data
        if(!File.Exists("MentorTracker.csv"))
        {
            var result = MessageBox.Show("MentorTracker.csv file could not be found, create a new file?","Mentor Roulette Tracker", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            if (result == DialogResult.Yes)
            {
                File.Create("MentorTracker.csv").Close();
            }
            else
            {
                return;
            }
        }
        using (TextFieldParser parser = new TextFieldParser("MentorTracker.csv"))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            while (!parser.EndOfData)
            {
                var fields = parser.ReadFields();
                if (fields is null) break;
                DutyHistory.Add(new DutyInfo(fields[0], fields[1] == "TRUE", fields[2] == "TRUE"));
            }
        }
        
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}