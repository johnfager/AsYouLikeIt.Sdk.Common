
namespace AsYouLikeIt.Sdk.Common.Hashing
{
    using AsYouLikeIt.Sdk.Common.Serialization;
    using System;
    using System.Runtime.Serialization;
    using System.Security.Cryptography;
    using System.Text;

    public static class ChecksumHash
    {

        public static string GetMD5Hash(object instance)
        {
            return instance.GetHash<MD5CryptoServiceProvider>();
        }

        public static string GetSHA1Hash(object instance)
        {
            return instance.GetHash<SHA1CryptoServiceProvider>();
        }

        public static string GetSHA256Hash(object instance)
        {
            return instance.GetHash<SHA256CryptoServiceProvider>();
        }

        public static string GetKeyedMD5Hash(object instance, byte[] key)
        {
            return instance.GetKeyedHash<HMACMD5>(key);
        }

        public static string GetKeyedSHA1Hash(object instance, byte[] key)
        {
            return instance.GetKeyedHash<HMACSHA1>(key);
        }

        public static string GetKeyedSHA256Hash(object instance, byte[] key)
        {
            return instance.GetKeyedHash<HMACSHA256>(key);
        }

        #region helpers

        private static string GetHash<T>(this object instance) where T : HashAlgorithm, new()
        {
            using (var cryptoServiceProvider = new T())
            {
                return ComputeHash(instance, cryptoServiceProvider);
            }
        }

        private static string GetKeyedHash<T>(this object instance, byte[] key) where T : KeyedHashAlgorithm, new()
        {
            using (var cryptoServiceProvider = new T { Key = key })
            {
                return ComputeHash(instance, cryptoServiceProvider);
            }
        }

        private static string ComputeHash<T>(object instance, T cryptoServiceProvider) where T : HashAlgorithm, new()
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }
            byte[] ser;
            if (instance is string strInstance)
            {
                ser = Encoding.UTF8.GetBytes(strInstance);
            }
            else if (instance is byte[] bytes)
            {
                ser = bytes;
            }
            else
            {
                try
                {
                    ser = Encoding.UTF8.GetBytes(Serializer.SerializeToJson(instance));
                }
                catch (Exception ex)
                {
                    throw new SerializationException(string.Format("Object of type '{0}' could not be serialized to JSON, so no hash could be created.", instance.GetType().FullName), ex);
                }
            }
            var hash = cryptoServiceProvider.ComputeHash(ser);

            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }
            return sb.ToString();
        }

        #endregion

    }
}
