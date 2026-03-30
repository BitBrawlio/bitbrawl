using System.Linq;
using UnityEngine;

namespace Utilities
{
    public static class SimpleCodeGenerator
    {
        private const string Dictionary = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string Generate(int length)
        {
            var chars = Enumerable.Range(0, length).Select(x => Dictionary[Random.Range(0, Dictionary.Length)]);
            return string.Join(string.Empty, chars);
        }
    }
}