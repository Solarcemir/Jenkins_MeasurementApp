
# MeasurementApp

This is a simple .NET console app for learning purposes. It reads a text file with numbers (one per line), validates them then calculates basic statistics (count, invalid count, min, max, average), and generates a JSON report.


## Structure
- `/src/MeasurementApp` — Main app source code
- `/tests/MeasurementApp.Tests` — Unit tests (to be implemented)

## How to build and run



```sh
dotnet build
dotnet run --project src/MeasurementApp data.txt
```

Make sure you have a `data.txt` file with numbers (one per line) in the project folder.

## Status
This project is a work in progress. I'm a student and still implementing features and tests. Any feedback is welcome!
