using System.Security.Cryptography;
using System.Text;

namespace AIMS.Models;
public class Password
{
    public string _encrypt(string toEncrypt)
    {
        string key = "neaeaP@55w0rd";
        try
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            using (var hashmd5 = MD5.Create()) // Use MD5.Create() instead of MD5CryptoServiceProvider
            {
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            }

            using (var tdes = TripleDES.Create()) // Use TripleDES.Create() instead of TripleDESCryptoServiceProvider
            {
                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var cTransform = tdes.CreateEncryptor())
                {
                    byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
                    return Convert.ToBase64String(resultArray, 0, resultArray.Length);
                }
            }
        }
        catch (Exception)
        {
            // MessageBox.Show(ex.Message);
        }
        return toEncrypt;
    }

    public string _decrypt(string cipherString)
    {
        string key = "neaeaP@55w0rd";
        try
        {
            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            using (var hashmd5 = MD5.Create()) // Use MD5.Create() instead of MD5CryptoServiceProvider
            {
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            }

            using (var tdes = TripleDES.Create()) // Use TripleDES.Create() instead of TripleDESCryptoServiceProvider
            {
                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                using (var cTransform = tdes.CreateDecryptor())
                {
                    byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
                    return UTF8Encoding.UTF8.GetString(resultArray);
                }
            }
        }
        catch (Exception)
        {
            // MessageBox.Show(ex.Message);
        }
        return key;
    }
}
