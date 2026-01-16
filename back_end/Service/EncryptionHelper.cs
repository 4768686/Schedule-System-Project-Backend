using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// 这是一个静态类
public static class EncryptionHelper
{
    // --- 这是加密方法 ---
    // 接收原始文件数据(byte[])和密钥(string)，返回加密后的数据(byte[])
    public static byte[] Encrypt(byte[] dataToEncrypt, string key)
    {
        // 使用AES算法创建一个加密器
        using (var aes = Aes.Create())
        {
            // --- 密钥处理 ---
            // AES需要一个32字节的密钥，我们用SHA256哈希算法从你的密码生成一个
            var keyBytes = new byte[32];
            var passwordBytes = Encoding.UTF8.GetBytes(key);
            Array.Copy(SHA256.HashData(passwordBytes), keyBytes, 32);
            aes.Key = keyBytes;

            // --- IV (初始化向量) ---
            // 这就像给保险箱加一个随机的初始密码，每次都不一样，更安全
            // 我们会把这个随机码存在加密文件的最前面
            aes.GenerateIV();
            var iv = aes.IV;

            // 创建一个内存流，用来组合 IV 和加密后的数据
            using (var outputStream = new MemoryStream())
            {
                // 先把16字节的IV写进去
                outputStream.Write(iv, 0, iv.Length);

                // 创建加密流，把加密后的数据写入 outputStream
                using (var cryptoStream = new CryptoStream(outputStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cryptoStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
                    cryptoStream.FlushFinalBlock(); // 确保所有数据都被写入
                }
                return outputStream.ToArray(); // 返回组合后的数据
            }
        }
    }

    // --- 这是解密方法 ---
    // 接收加密后的数据(byte[])和密钥(string)，返回原始文件数据(byte[])
    public static byte[] Decrypt(byte[] dataToDecrypt, string key)
    {
        using (var aes = Aes.Create())
        {
            // --- 密钥处理 (和加密时完全一样) ---
            var keyBytes = new byte[32];
            var passwordBytes = Encoding.UTF8.GetBytes(key);
            Array.Copy(SHA256.HashData(passwordBytes), keyBytes, 32);
            aes.Key = keyBytes;

            // 创建一个内存流来读取加密数据
            using (var inputStream = new MemoryStream(dataToDecrypt))
            {
                // --- 提取 IV ---
                // 先从文件开头读取16字节的IV
                var iv = new byte[16];
                inputStream.Read(iv, 0, iv.Length);
                aes.IV = iv;

                // 创建一个内存流来存放解密后的数据
                using (var outputStream = new MemoryStream())
                {
                    // 创建解密流，从 inputStream 读取并解密，然后写入 outputStream
                    using (var cryptoStream = new CryptoStream(inputStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        cryptoStream.CopyTo(outputStream);
                    }
                    return outputStream.ToArray(); // 返回解密后的原始数据
                }
            }
        }
    }
}
//密钥位于appsetting.json