using System.Globalization;
using Regira.Office.Csv.CsvHelper;

namespace PIM.DataGenerator.Infrastructure;

/// <summary>Reads the CSV files that ship with the generator (Assets/*.csv).</summary>
internal static class CsvAssets
{
    public static string GetPath(string fileName)
        => Path.Combine(AppContext.BaseDirectory, "Assets", fileName);

    // the callers are Lazy/static initializers, so this blocks: a console app has no synchronization context to deadlock on
    public static List<T> Read<T>(string fileName)
        => new CsvManager<T>(new CsvHelperOptions { Culture = CultureInfo.InvariantCulture })
            .Read(File.ReadAllText(GetPath(fileName)))
            .GetAwaiter().GetResult();
}
