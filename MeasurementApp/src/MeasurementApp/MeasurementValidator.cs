public static class MeasurementValidator
{
  /// <summary>
  /// check if a passed value is a valid number and check if its in range
  /// </summary>
  /// <param name="v"></param>
  /// <returns> true if valid otherwise false </returns>
  ///  
  public static bool IsValid(string v)
  { 
    double result;
    return double.TryParse(v,out result);
  }

//check if our number is withing the range
  public static bool IsInRange(double value, double min, double max)
  {
    if (value >= min && value <= max) {return true;}
    else {return false;}
  }

}

