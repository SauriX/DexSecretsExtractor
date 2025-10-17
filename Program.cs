using System;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        string dexPath = "classes.dex"; // Ruta al archivo dex extraído
        if (!File.Exists(dexPath))
        {
            Console.WriteLine("No se encontró el archivo classes.dex");
            return;
        }

        byte[] dexBytes = File.ReadAllBytes(dexPath);

        string aesKey = ReadString(dexBytes, 1277527, 24);
        string vbdmHmac1 = ReadString(dexBytes, 1494074, 24);
        string vbdmHmac2 = ReadString(dexBytes, 1249063, 24);
        string vbcHmac1 = ReadString(dexBytes, 1241640, 24);
        string vbcHmac2 = ReadString(dexBytes, 1466955, 24);
        string beHmac1 = ReadString(dexBytes, 1580157, 24);
        string beHmac2 = ReadString(dexBytes, 1593759, 24);

        int[] vbdmCipher = ReadIntArray(dexBytes, 1080145, 16);
        int[] beCipher = ReadIntArray(dexBytes, 1080217, 16);

        Console.WriteLine("🔐 AES Key: " + aesKey);
        Console.WriteLine("🔑 VBDM HMAC Keys: " + vbdmHmac1 + " / " + vbdmHmac2);
        Console.WriteLine("🔑 VBC HMAC Keys: " + vbcHmac1 + " / " + vbcHmac2);
        Console.WriteLine("🔑 BE HMAC Keys: " + beHmac1 + " / " + beHmac2);

        Console.WriteLine("🔁 VBDM Substitution Cipher:");
        Console.WriteLine(string.Join(", ", vbdmCipher));

        Console.WriteLine("🔁 BE Substitution Cipher:");
        Console.WriteLine(string.Join(", ", beCipher));
    }

    static string ReadString(byte[] data, int offset, int length)
    {
        return Encoding.UTF8.GetString(data, offset, length);
    }

    static int[] ReadIntArray(byte[] data, int offset, int count)
    {
        int[] result = new int[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = BitConverter.ToInt32(data, offset + i * 4);
        }
        return result;
    }
}