using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShortUrl.Application.Common
{
    public static class BaseEncoder
    {
        private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private const int MinLength = 6;
        private const int Offset = 100000;

        public static string Encode(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be positive");

            var encoded = id + Offset;
            encoded = HashId(encoded);

            var result = new StringBuilder();

            while (encoded > 0)
            {
                result.Insert(0, Alphabet[encoded % 62]);
                encoded /= 62;
            }

            while (result.Length < MinLength)
            {
                var paddingChar = Alphabet[(id * result.Length) % 26];
                result.Insert(0, paddingChar);
            }

            return result.ToString();
        }

        private static int HashId(int id)
        {
            unchecked
            {
                int hash = id;
                hash = ((hash >> 16) ^ hash) * 0x45d9f3b;
                hash = ((hash >> 16) ^ hash) * 0x45d9f3b;
                hash = (hash >> 16) ^ hash;
                return Math.Abs(hash);
            }
        }
    }
}
