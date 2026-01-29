using System.Text.Json; // use serialize
using System.IO;

public static class ReportWriter

// REPORT THE RESULTS 
{
  public static void WriteReport (string filePath, MeasurementStats stats)
  {
    string parsedString = JsonSerializer.Serialize(stats);
    File.WriteAllText(filePath, parsedString);
  }

}


