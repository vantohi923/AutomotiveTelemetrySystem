using System;
using System.Collections.Generic;

namespace TelemetryCore.Ecu
{
    /// <summary>One "Name = Value" pair read from the file.</summary>
    public class ParameterFileEntry
    {
        public ParameterFileEntry(int lineNumber, string name, string value)
        {
            LineNumber = lineNumber;
            Name = name;
            Value = value;
        }

        public int LineNumber { get; }
        public string Name { get; }
        public string Value { get; }
    }

    /// <summary>
    /// Reads text like "SW Version = 1234; HW Version = 5678".
    /// Pairs are separated by ';' or by a new line. Lines starting with '#' are comments.
    /// It checks only the format; it does not know which parameters exist.
    /// </summary>
    public static class ParameterFileParser
    {
        public static List<ParameterFileEntry> Parse(string text, out List<string> errors)
        {
            var entries = new List<ParameterFileEntry>();
            var namesFound = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
            {
                errors.Add("The file is empty.");
                return entries;
            }

            string[] lines = text.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                if (lines[i].TrimStart().StartsWith("#")) continue;

                foreach (string part in lines[i].Split(';'))
                {
                    if (string.IsNullOrWhiteSpace(part)) continue;

                    // Only the first '=' is the separator, so a value may contain '='.
                    int separator = part.IndexOf('=');
                    if (separator < 0)
                    {
                        errors.Add($"Line {lineNumber}: '{part.Trim()}' is not in the format 'Name = Value'.");
                        continue;
                    }

                    string name = part.Substring(0, separator).Trim();
                    string value = part.Substring(separator + 1).Trim();

                    if (name.Length == 0)
                    {
                        errors.Add($"Line {lineNumber}: the parameter name is missing.");
                    }
                    else if (value.Length == 0)
                    {
                        errors.Add($"Line {lineNumber}: '{name}' has no value.");
                    }
                    else if (!namesFound.Add(name))
                    {
                        errors.Add($"Line {lineNumber}: '{name}' appears more than once in the file.");
                    }
                    else
                    {
                        entries.Add(new ParameterFileEntry(lineNumber, name, value));
                    }
                }
            }

            if (entries.Count == 0 && errors.Count == 0)
            {
                errors.Add("The file does not contain any parameter.");
            }

            return entries;
        }
    }
}
