using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BruteForce1
{
    static class BruteForceGenerator
    {
        public static void Generate(string filePath, int minLength, int maxLength, bool digits = true, bool letters = true)
        {
            ValidateParameters(filePath, minLength, maxLength, digits, letters);

            EnsureDirectoryExists(filePath);

            string charachterSet = BuildCharachterSet(digits, letters);

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                for (int length = minLength; length <= maxLength; length++)
                {
                    GeneratePasswordsOfLength(writer, charachterSet, length);
                }
            }
            Console.WriteLine($"Password generation is completed. Output written to: {filePath}");
        }

        private static string BuildCharachterSet(bool digits, bool letters)
        {
            string charachterSet = "";

            if (digits)
            {
                charachterSet += "0123456789";
            }

            if (letters)
            {
                charachterSet += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            }

            return charachterSet;
        }

        private static void GeneratePasswordsOfLength(StreamWriter writer, string charachterSet, int length)
        {
            GenerateRecursive(writer, charachterSet, "", length);
        
        }

        private static void GenerateRecursive(StreamWriter writer, string charachterSet, string current, int remainingLength)
        {
            if (remainingLength == 0)
            {
                writer.WriteLine(current);
                return;
            }

            foreach (char c in charachterSet)
            {
                GenerateRecursive(writer, charachterSet, current + c, remainingLength - 1);
            }
        }

        private static void ValidateParameters(string filePath, int minLength, int maxLength, bool digits, bool letters)
        {
            if(filePath==null)
                throw new ArgumentNullException(nameof(filePath), "FilePath cannot be null.");
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("FilePath cannot be empty or whitespace.", nameof(filePath));
            if (minLength < 1)
                throw new ArgumentOutOfRangeException(nameof(minLength), "minLength must be at least 1.");
            if (maxLength < minLength)
                throw new ArgumentOutOfRangeException(nameof(maxLength), "maxLength must be greater than or equal to minLength.");
            if (!digits && !letters)
                throw new ArgumentException("At least one of 'digits' or 'letters' must be true.");
        }
        private static void EnsureDirectoryExists(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if(!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
