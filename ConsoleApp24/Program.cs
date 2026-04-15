using System.Collections.Concurrent;
using System.Diagnostics;

var sw = Stopwatch.StartNew();

// =====================
// 1. ТРИ ФАЙЛА
// =====================
Console.WriteLine("=== 3 файла ===");

var t1Start = sw.Elapsed;

string basePath = AppContext.BaseDirectory;

string[] files =
{
    Path.Combine(basePath, "Files", "file1.txt"),
    Path.Combine(basePath, "Files", "file2.txt"),
    Path.Combine(basePath, "Files", "file3.txt")
};

var resultThree = await CountSpacesParallelAsync(files);

foreach (var item in resultThree)
{
    Console.WriteLine($"{Path.GetFileName(item.Key)}: {item.Value}");
}

var t1End = sw.Elapsed;
Console.WriteLine($"Время (3 файла): {(t1End - t1Start).TotalMilliseconds:F2} ms");


// =====================
// 2. ПАПКА
// =====================
Console.WriteLine("\n=== Папка ===");

var t2Start = sw.Elapsed;

string folderPath = Path.Combine(basePath, "FolderForMethod");

var resultFolder = await CountSpacesInFolderAsync(folderPath);

foreach (var item in resultFolder)
{
    Console.WriteLine($"{Path.GetFileName(item.Key)}: {item.Value}");
}

var t2End = sw.Elapsed;
Console.WriteLine($"Время (папка): {(t2End - t2Start).TotalMilliseconds:F2} ms");


// =====================
// 3. ОБЩЕЕ ВРЕМЯ
// =====================
sw.Stop();

Console.WriteLine($"\nОбщее время: {sw.Elapsed.TotalMilliseconds:F2} ms");
Console.ReadLine();



static async Task<ConcurrentDictionary<string, int>> CountSpacesParallelAsync(string[] files)
{
    var result = new ConcurrentDictionary<string, int>();

    var options = new ParallelOptions
    {
        MaxDegreeOfParallelism = Environment.ProcessorCount
    };

    await Parallel.ForEachAsync(files, options, async (file, ct) =>
    {
        try
        {
            if (!File.Exists(file))
            {
                result[file] = 0;
                return;
            }

            string content = await File.ReadAllTextAsync(file, ct);
            int count = content.Count(c => c == ' ');

            result[file] = count;
        }
        catch
        {
            result[file] = 0;
        }
    });

    return result;
}

static async Task<ConcurrentDictionary<string, int>> CountSpacesInFolderAsync(string folderPath)
{
    if (!Directory.Exists(folderPath))
        return new ConcurrentDictionary<string, int>();

    var files = Directory.GetFiles(folderPath);

    return await CountSpacesParallelAsync(files);
}