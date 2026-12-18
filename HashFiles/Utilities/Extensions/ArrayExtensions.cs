namespace HashFiles.Utilities.Extensions;

public static class ArrayExtensions
{
    extension(byte[] array)
    {
        public string ToHexStringLower()
        {
            return Convert.ToHexStringLower(array);
        }
    }
}
