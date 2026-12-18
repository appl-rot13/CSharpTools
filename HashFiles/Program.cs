using HashFiles.Utilities.Extensions;
using System.Security.Cryptography;

var targetDirPath = AppContext.BaseDirectory;
var outputFilePath = "HashList.txt";

var ret = Directory.EnumerateFiles(targetDirPath, "*", SearchOption.AllDirectories).AsParallel()
    .Select(filePath => (filePath, ComputeHash(filePath).ToHexStringLower()))
    .OrderBy(t => t.filePath, StringComparer.Ordinal);

using (var stream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
using (var writer = new StreamWriter(stream))
{
    foreach (var (filePath, hash) in ret)
    {
        writer.WriteLine($"{hash} \"{filePath}\"");
    }
}

return;

static byte[] ComputeHash(string filePath)
{
    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
    using (var hashAlgorithm = SHA1.Create())
    {
        return hashAlgorithm.ComputeHash(stream);
    }
}
