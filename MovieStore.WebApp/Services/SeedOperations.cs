using System.Security.Cryptography;

namespace MovieStore.WebApp.Services
{
    public static class SeedOperations
    {
        public static int Combine(int seed1, int seed2)
        {
            return Combine(BitConverter.GetBytes(seed1), BitConverter.GetBytes(seed2));
        }

        public static int Combine(long seed1, int seed2)
        {
            return Combine(BitConverter.GetBytes(seed1), BitConverter.GetBytes(seed2));
        }

        private static int Combine(byte[] bytes1, byte[] bytes2)
        {
            var bytes = new byte[bytes1.Length + bytes2.Length];
            Buffer.BlockCopy(bytes1, 0, bytes, 0, bytes1.Length);
            Buffer.BlockCopy(bytes2, bytes1.Length, bytes, 0, bytes2.Length);
            return BitConverter.ToInt32(SHA256.HashData(bytes));
        }
    }
}
