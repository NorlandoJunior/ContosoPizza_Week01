using System.Text;
using System.IO;

public class SalesReportService
{
    public string GenerateSalesSummary(string directoryPath)
    {
        StringBuilder report = new StringBuilder();

        decimal grandTotal = 0m;

        report.AppendLine("Sales Summary");
        report.AppendLine("----------------------------");
        report.AppendLine();

        report.AppendLine("Details:");

        string[] files = Directory.GetFiles(directoryPath, "*.txt");

        foreach (var file in files)
        {
            string fileName = Path.GetFileName(file);
            string content = File.ReadAllText(file);

            if (decimal.TryParse(content, out decimal fileTotal))
            {
                grandTotal += fileTotal;
                report.AppendLine($" {fileName}: {fileTotal.ToString("C")}");
            }
            else
            {
                report.AppendLine($" {fileName}: Invalid data");
            }
        }

        report.Insert(report.ToString().IndexOf("Details:"),
            $" Total Sales: {grandTotal.ToString("C")}\n\n");

        return report.ToString();
    }
}
