using HashDirs.Utilities.Extensions;
using System.Security.Cryptography;
using System.Text;

var targetDirectoryPath = AppContext.BaseDirectory;
var targetDirectoryInfo = new DirectoryInfo(targetDirectoryPath);

var directories = targetDirectoryInfo.EnumerateDirectories("*", SearchOption.TopDirectoryOnly);
foreach (var directory in directories)
{
    var file = directory.GetLatestModifiedFile(SearchOption.AllDirectories);
    if (file == null)
    {
        continue;
    }

    var hash = (await ComputeHash(directory, HashAlgorithmName.SHA256)).ToHexStringLower();
    Console.WriteLine($"{hash[..12]}\t{directory.Name}\t{file.LastWriteTime:yyyy-MM-dd HH:mm:ss}\t{file.Name}");
}

Console.ReadLine();

static async Task<byte[]> ComputeHash(DirectoryInfo directory, HashAlgorithmName hashAlgorithm)
{
    using var hash = IncrementalHash.CreateHash(hashAlgorithm);

    var files = directory.EnumerateFiles("*", SearchOption.AllDirectories)
        .Select(file => (file, path: Path.GetRelativePath(directory.FullName, file.FullName)))
        .OrderBy(t => t.path, StringComparer.Ordinal);

    foreach (var (file, path) in files)
    {
        // ファイルパス
        var pathBytes = Encoding.UTF8.GetBytes(path);
        hash.AppendInt64(pathBytes.Length);
        hash.AppendData(pathBytes);

        // ファイル内容
        hash.AppendInt64(file.Length);
        await hash.AppendFileDataAsync(file.FullName);
    }

    return hash.GetHashAndReset();
}
