using System;
using System.IO;
using System.Security.Cryptography;

namespace RGuang.Kit
{
    /// <summary>
    /// AES加密工具类（CBC模式 + PKCS7填充）
    /// </summary>
    public static class AESKit
    {
        private const int KeySize = 256; // 密钥大小（位）
        private const int BlockSize = 128; // 块大小（位）

        /// <summary>
        /// 生成随机密钥和IV
        /// </summary>
        /// <returns>(Key: 32字节, IV: 16字节)</returns>
        public static (byte[] Key, byte[] IV) GenerateKeyAndIV()
        {
            using (var aes = Aes.Create())
            {
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.GenerateKey();
                aes.GenerateIV();
                return (aes.Key, aes.IV);
            }
        }

        /// <summary>
        /// AES加密
        /// </summary>
        /// <param name="data">待加密的明文数据</param>
        /// <param name="key">密钥（必须32字节）</param>
        /// <param name="iv">初始化向量（必须16字节）</param>
        /// <returns>加密后的密文</returns>
        public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("数据不能为空", nameof(data));
            if (key == null || key.Length != KeySize / 8)
                throw new ArgumentException($"密钥长度必须为{KeySize / 8}字节", nameof(key));
            if (iv == null || iv.Length != BlockSize / 8)
                throw new ArgumentException($"IV长度必须为{BlockSize / 8}字节", nameof(iv));

            using (var aes = Aes.Create())
            {
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(data, 0, data.Length);
                        cs.FlushFinalBlock();
                    }
                    return ms.ToArray();
                }
            }
        }

        /// <summary>
        /// AES解密
        /// </summary>
        /// <param name="data">待解密的密文数据</param>
        /// <param name="key">密钥（必须32字节）</param>
        /// <param name="iv">初始化向量（必须16字节）</param>
        /// <returns>解密后的明文</returns>
        public static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
        {
            if (data == null || data.Length == 0)
                throw new ArgumentException("数据不能为空", nameof(data));
            if (key == null || key.Length != KeySize / 8)
                throw new ArgumentException($"密钥长度必须为{KeySize / 8}字节", nameof(key));
            if (iv == null || iv.Length != BlockSize / 8)
                throw new ArgumentException($"IV长度必须为{BlockSize / 8}字节", nameof(iv));

            using (var aes = Aes.Create())
            {
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = key;
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(data))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    // 修复：循环读取确保获取所有数据
                    using (var resultMs = new MemoryStream())
                    {
                        var buffer = new byte[BufferSize];
                        int bytesRead;
                        while ((bytesRead = cs.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            resultMs.Write(buffer, 0, bytesRead);
                        }
                        return resultMs.ToArray();
                    }
                }
            }
        }

        private const int BufferSize = 4096;
    }
}