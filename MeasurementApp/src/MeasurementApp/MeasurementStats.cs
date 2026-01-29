public class MeasurementStats
{
  
  //fields
  public int Count { get; set; }
  public int InvalidCount{get;set;}
  public double Min { get; set; }
  public double Max { get; set; }
  public double Average { get; set; }


  // get measurements basics 
  public static MeasurementStats Compute(IEnumerable<string> values, double min, double max)
  {
    // parse only valid numbers
    var validNumbers = values.Where(v => MeasurementValidator.IsValid(v)).Select(v=> double.Parse(v));
    // keep only valid numbers in range
    var inRangeNumbers = validNumbers.Where(v => MeasurementValidator.IsInRange(v,min,max)).ToList();

    int count = inRangeNumbers.Count;
    double min_num = inRangeNumbers.Min();
    double max_num = inRangeNumbers.Max();
    double average = inRangeNumbers.Average();

    int invalidCount = values.Count() - inRangeNumbers.Count();

    //return measurements
    return new MeasurementStats {Count = count , InvalidCount = invalidCount, Average = average, Min = min_num, Max = max_num};

  }



}

