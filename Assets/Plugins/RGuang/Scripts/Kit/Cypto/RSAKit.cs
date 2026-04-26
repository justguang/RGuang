using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RGuang.Kit
{
    /// <summary>
    /// RSA加密工具类
    /// </summary>
    public static class RSAKit
    {
        private const int DefaultKeySize = 2048;

        /// <summary>
        /// 生成RSA密钥对
        /// </summary>
        /// <returns>(公钥XML, 私钥XML)</returns>
        public static (string PublicKey, string PrivateKey) GenerateKeyPair(int keySize = DefaultKeySize)
        {
            using (var rsa = RSA.Create(keySize))
            {
                return (rsa.ToXmlString(false), rsa.ToXmlString(true));
            }
        }

        /// <summary>
        /// 异步生成RSA密钥对（兼容性保留）
        /// </summary>
        public static async Task<(string PublicKey, string PrivateKey)> GenerateKeyPairAsync(int keySize = DefaultKeySize)
        {
            return await Task.Run(() => GenerateKeyPair(keySize));
        }

        /// <summary>
        /// 使用公钥加密数据
        /// </summary>
        /// <param name="publicKey">公钥XML字符串</param>
        /// <param name="data">待加密的明文</param>
        /// <returns>Base64编码的密文</returns>
        public static string Encrypt(string publicKey, string data)
        {
            if (string.IsNullOrEmpty(publicKey))
                throw new ArgumentException("公钥不能为空", nameof(publicKey));
            if (string.IsNullOrEmpty(data))
                throw new ArgumentException("数据不能为空", nameof(data));

            using (var rsa = RSA.Create())
            {
                try
                {
                    rsa.FromXmlString(publicKey);
                    var dataBytes = Encoding.UTF8.GetBytes(data);

                    // RSA加密有长度限制，大数据应分段或使用混合加密
                    if (dataBytes.Length > rsa.KeySize / 8 - 42) // PKCS#1 v1.5 padding overhead
                        throw new ArgumentException($"数据过长，RSA加密最大支持{(rsa.KeySize / 8 - 42)}字节");

                    var encryptedBytes = rsa.Encrypt(dataBytes, RSAEncryptionPadding.Pkcs1);
                    return Convert.ToBase64String(encryptedBytes);
                }
                catch (CryptographicException ex)
                {
                    throw new CryptographicException("RSA加密失败，请检查公钥格式是否正确", ex);
                }
            }
        }

        /// <summary>
        /// 异步使用公钥加密数据
        /// </summary>
        public static async Task<string> EncryptAsync(string publicKey, string data)
        {
            return await Task.Run(() => Encrypt(publicKey, data));
        }

        /// <summary>
        /// 使用私钥解密数据
        /// </summary>
        /// <param name="privateKey">私钥XML字符串</param>
        /// <param name="encryptedData">Base64编码的密文</param>
        /// <returns>解密后的明文</returns>
        public static string Decrypt(string privateKey, string encryptedData)
        {
            if (string.IsNullOrEmpty(privateKey))
                throw new ArgumentException("私钥不能为空", nameof(privateKey));
            if (string.IsNullOrEmpty(encryptedData))
                throw new ArgumentException("加密数据不能为空", nameof(encryptedData));

            using (var rsa = RSA.Create())
            {
                try
                {
                    rsa.FromXmlString(privateKey);
                    var encryptedBytes = Convert.FromBase64String(encryptedData);
                    var decryptedBytes = rsa.Decrypt(encryptedBytes, RSAEncryptionPadding.Pkcs1);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
                catch (FormatException ex)
                {
                    throw new FormatException("加密数据格式错误，请确保是有效的Base64字符串", ex);
                }
                catch (CryptographicException ex)
                {
                    throw new CryptographicException("RSA解密失败，请检查私钥或数据完整性", ex);
                }
            }
        }

        /// <summary>
        /// 异步使用私钥解密数据
        /// </summary>
        public static async Task<string> DecryptAsync(string privateKey, string encryptedData)
        {
            return await Task.Run(() => Decrypt(privateKey, encryptedData));
        }
    }
}
