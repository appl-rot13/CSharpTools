namespace HashDirs.Utilities.Extensions;

public static class DirectoryInfoExtensions
{
    extension(DirectoryInfo directoryInfo)
    {
        public FileInfo? GetLatestModifiedFile(SearchOption searchOption)
        {
            return directoryInfo
                .EnumerateFiles("*", searchOption)
                .MaxBy(file => file.LastWriteTimeUtc);
        }
    }
}
