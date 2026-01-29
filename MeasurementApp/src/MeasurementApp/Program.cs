using System;
using System.IO;
using System.Collections.Generic;



class Program
{
  
  static void Main (String[] args){

    //check if theres any argument
     if (args.Length >= 1){Console.WriteLine("txt file accepted");}
        else{Console.WriteLine("no arg for file");
              Environment.Exit(0);}


    // read lines
    IEnumerable<string> values;
    values = File.ReadLines(args[0]);
    Console.WriteLine("Reading data");

    //get stats
    double min = 0 , max = 1000;
    var stats = MeasurementStats.Compute(values, min,max);

    // use function to write report
    ReportWriter.WriteReport("report.json",stats);

    // generate report
    Console.WriteLine("Report generated");


  }




}


