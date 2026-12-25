using System;
using System.Collections.Generic;
using System.Text;

namespace TelemetryCore.Utils
{
    public static class StringUtils
    {
        /// <summary>
        /// Removes duplicate characters, keeping the first occurrence of each one
        /// and the original order. Example: "programming" -> "progamin".
        /// </summary>
        public static string RemoveDuplicates(string input)
        {
            if (input == null) throw new ArgumentNullException(nameof(input));

            var seen = new HashSet<char>();
            var result = new StringBuilder();

            foreach (char c in input)
            {
                // Add returns false when the character is already in the set.
                if (seen.Add(c))
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }
    }
}
