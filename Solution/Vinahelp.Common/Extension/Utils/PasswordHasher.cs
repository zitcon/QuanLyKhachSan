using System.Security.Cryptography;

namespace Vinahelp.Common.Extension.Utils
{
    public class PasswordHasher
    {
        private const int SaltSize = 32; // 256 bit
        private const int HashSize = 32; // 256 bit
        private const int Iterations = 10000; // Số lần lặp PBKDF2

        /// <summary>
        /// Hash mật khẩu với salt ngẫu nhiên
        /// </summary>
        /// <param name="password">Mật khẩu cần hash</param>
        /// <returns>Chuỗi hash đã được encode (salt + hash)</returns>
        public static string HashPassword(string password)
        {
            // Tạo salt ngẫu nhiên
            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);

            // Hash password với salt
            byte[] hash = HashPasswordWithSalt(password, salt);

            // Kết hợp salt + hash và encode base64
            byte[] hashBytes = new byte[SaltSize + HashSize];
            Array.Copy(salt, 0, hashBytes, 0, SaltSize);
            Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

            return Convert.ToBase64String(hashBytes);
        }


        /// <summary>
        /// Xác thực mật khẩu
        /// </summary>
        /// <param name="password">Mật khẩu cần kiểm tra</param>
        /// <param name="hashedPassword">Hash đã lưu trong database</param>
        /// <returns>True nếu mật khẩu đúng</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                // Decode hash từ base64
                byte[] hashBytes = Convert.FromBase64String(hashedPassword);

                // Tách salt và hash
                byte[] salt = new byte[SaltSize];
                Array.Copy(hashBytes, 0, salt, 0, SaltSize);

                byte[] storedHash = new byte[HashSize];
                Array.Copy(hashBytes, SaltSize, storedHash, 0, HashSize);

                // Hash password với salt đã lưu
                byte[] computedHash = HashPasswordWithSalt(password, salt);

                // So sánh hash
                return SlowEquals(storedHash, computedHash);
            }
            catch
            {
                return false;
            }
        }




        /// <summary>
        /// Hash password với salt sử dụng PBKDF2-SHA256
        /// </summary>
        private static byte[] HashPasswordWithSalt(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        /// <summary>
        /// So sánh an toàn để tránh timing attack
        /// </summary>
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }


        ///// <summary>
        ///// Generates a hash for the given plain text value and returns a
        ///// base64-encoded result. Before the hash is computed, a random salt
        ///// is generated and appended to the plain text. This salt is stored at
        ///// the end of the hash value, so it can be used later for hash
        ///// verification.
        ///// </summary>
        ///// <param name="plainText">
        ///// Plaintext value to be hashed. The function does not check whether
        ///// this parameter is null.
        ///// </param>
        ///// <param name="hashAlgorithm">
        ///// Name of the hash algorithm. Allowed values are: "MD5", "SHA1",
        ///// "SHA256", "SHA384", and "SHA512" (if any other value is specified
        ///// MD5 hashing algorithm will be used). This value is case-insensitive.
        ///// </param>
        ///// <param name="saltBytes">
        ///// Salt bytes. This parameter can be null, in which case a random salt
        ///// value will be generated.
        ///// </param>
        ///// <returns>
        ///// Hash value formatted as a base64-encoded string.
        ///// </returns>
        //public static string ComputeHash(this string plainText,
        //                             string hashAlgorithm,
        //                             byte[] saltBytes)
        //{
        //    // If salt is not specified, generate it on the fly.
        //    if (saltBytes == null)
        //    {
        //        // Define min and max salt sizes.
        //        const int minSaltSize = 4;
        //        const int maxSaltSize = 8;

        //        // Generate a random number for the size of the salt.
        //        var random = new Random();
        //        int saltSize = random.Next(minSaltSize, maxSaltSize);

        //        // Allocate a byte array, which will hold the salt.
        //        saltBytes = new byte[saltSize];

        //        // Initialize a random number generator.
        //        //var rng = new RNGCryptoServiceProvider();
        //        var rng = RandomNumberGenerator.Create();

        //        // Fill the salt with cryptographically strong byte values.
        //        rng.GetNonZeroBytes(saltBytes);
        //    }

        //    // Convert plain text into a byte array.
        //    byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

        //    // Allocate array, which will hold plain text and salt.
        //    var plainTextWithSaltBytes =
        //            new byte[plainTextBytes.Length + saltBytes.Length];

        //    // Copy plain text bytes into resulting array.
        //    for (int i = 0; i < plainTextBytes.Length; i++)
        //        plainTextWithSaltBytes[i] = plainTextBytes[i];

        //    // Append salt bytes to the resulting array.
        //    for (int i = 0; i < saltBytes.Length; i++)
        //        plainTextWithSaltBytes[plainTextBytes.Length + i] = saltBytes[i];

        //    // Because we support multiple hashing algorithms, we must define
        //    // hash object as a common (abstract) base class. We will specify the
        //    // actual hashing algorithm class later during object creation.
        //    HashAlgorithm hash;

        //    // Make sure hashing algorithm name is specified.
        //    if (hashAlgorithm == null)
        //        hashAlgorithm = "";

        //    // Initialize appropriate hashing algorithm class.
        //    switch (hashAlgorithm.ToUpper())
        //    {
        //        case "SHA1":
        //            hash = new SHA1Managed();
        //            //hash = SHA1.Create();
        //            break;

        //        case "SHA256":
        //            hash = new SHA256Managed();
        //            //hash = SHA256.Create();
        //            break;

        //        case "SHA384":
        //            hash = new SHA384Managed();
        //            //hash = SHA384.Create();
        //            break;

        //        case "SHA512":
        //            hash = new SHA512Managed();
        //            //hash = SHA512.Create();
        //            break;

        //        default:
        //            hash = new MD5CryptoServiceProvider();
        //            //hash = MD5.Create();
        //            break;
        //    }

        //    // Compute hash value of our plain text with appended salt.
        //    byte[] hashBytes = hash.ComputeHash(plainTextWithSaltBytes);

        //    // Create array which will hold hash and original salt bytes.
        //    var hashWithSaltBytes = new byte[hashBytes.Length +
        //                                        saltBytes.Length];

        //    // Copy hash bytes into resulting array.
        //    for (int i = 0; i < hashBytes.Length; i++)
        //        hashWithSaltBytes[i] = hashBytes[i];

        //    // Append salt bytes to the result.
        //    for (int i = 0; i < saltBytes.Length; i++)
        //        hashWithSaltBytes[hashBytes.Length + i] = saltBytes[i];

        //    // Convert result into a base64-encoded string.
        //    string hashValue = Convert.ToBase64String(hashWithSaltBytes);

        //    // Return the result.
        //    return hashValue;
        //}




        ///// <summary>
        ///// Compares a hash of the specified plain text value to a given hash
        ///// value. Plain text is hashed with the same salt value as the original
        ///// hash.
        ///// </summary>
        ///// <param name="plainText">
        ///// Plain text to be verified against the specified hash. The function
        ///// does not check whether this parameter is null.
        ///// </param>
        ///// <param name="hashAlgorithm">
        ///// Name of the hash algorithm. Allowed values are: "MD5", "SHA1", 
        ///// "SHA256", "SHA384", and "SHA512" (if any other value is specified,
        ///// MD5 hashing algorithm will be used). This value is case-insensitive.
        ///// </param>
        ///// <param name="hashValue">
        ///// Base64-encoded hash value produced by ComputeHash function. This value
        ///// includes the original salt appended to it.
        ///// </param>
        ///// <returns>
        ///// If computed hash mathes the specified hash the function the return
        ///// value is true; otherwise, the function returns false.
        ///// </returns>
        //public static bool VerifyHash(this string plainText,
        //                              string hashAlgorithm,
        //                              string hashValue)
        //{
        //    // Convert base64-encoded hash value into a byte array.
        //    byte[] hashWithSaltBytes = Convert.FromBase64String(hashValue);

        //    // We must know size of hash (without salt).
        //    int hashSizeInBits;

        //    // Make sure that hashing algorithm name is specified.
        //    if (hashAlgorithm == null)
        //        hashAlgorithm = "";

        //    // Size of hash is based on the specified algorithm.
        //    switch (hashAlgorithm.ToUpper())
        //    {
        //        case "SHA1":
        //            hashSizeInBits = 160;
        //            break;

        //        case "SHA256":
        //            hashSizeInBits = 256;
        //            break;

        //        case "SHA384":
        //            hashSizeInBits = 384;
        //            break;

        //        case "SHA512":
        //            hashSizeInBits = 512;
        //            break;

        //        default: // Must be MD5
        //            hashSizeInBits = 128;
        //            break;
        //    }

        //    // Convert size of hash from bits to bytes.
        //    int hashSizeInBytes = hashSizeInBits / 8;

        //    // Make sure that the specified hash value is long enough.
        //    if (hashWithSaltBytes.Length < hashSizeInBytes)
        //        return false;

        //    // Allocate array to hold original salt bytes retrieved from hash.
        //    var saltBytes = new byte[hashWithSaltBytes.Length -
        //                                hashSizeInBytes];

        //    // Copy salt from the end of the hash to the new array.
        //    for (int i = 0; i < saltBytes.Length; i++)
        //        saltBytes[i] = hashWithSaltBytes[hashSizeInBytes + i];

        //    // Compute a new hash string.
        //    string expectedHashString =
        //                ComputeHash(plainText, hashAlgorithm, saltBytes);

        //    // If the computed hash matches the specified hash,
        //    // the plain text value must be correct.
        //    return (hashValue == expectedHashString);
        //}
    }
}

