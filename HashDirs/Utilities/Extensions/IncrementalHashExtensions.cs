namespace HashDirs.Utilities.Extensions;

using System.Buffers;
using System.Buffers.Binary;
using System.Security.Cryptography;

public static class IncrementalHashExtensions
{
    extension(IncrementalHash hash)
    {
        public void AppendInt64(long value)
        {
            Span<byte> buffer = stackalloc byte[sizeof(long)];
            BinaryPrimitives.WriteInt64LittleEndian(buffer, value);

            hash.AppendData(buffer);
        }

        public async Task AppendFileDataAsync(string filePath)
        {
            const int bufferSize = 64 * 1024;
            var buffer = ArrayPool<byte>.Shared.Rent(bufferSize);

            try
            {
                await using var stream = new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize,
                    FileOptions.Asynchronous | FileOptions.SequentialScan);

                int readBytes;
                while ((readBytes = await stream.ReadAsync(buffer)) > 0)
                {
                    hash.AppendData(buffer, 0, readBytes);
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }
    }
}
