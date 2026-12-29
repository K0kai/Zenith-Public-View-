using System.Text.RegularExpressions;

namespace Scout.Shared.Extensions
{
    internal static partial class Strings
    {

        public static string SplitCamelCase(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Insert a space before every capital letter that’s not at the start
            return SplitCamelCaseRegex().Replace(input, " $1");
        }

        /// <summary>
        /// Returns the cosine similarity between two strings as a double.
        /// </summary>
        /// <param name="s1"></param>
        /// <param name="s2"></param>
        /// <returns></returns>
        public static double CosineSimilarity(string s1, string s2)
        {
            var words1 = s1.ToLower().Split(' ').GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
            var words2 = s2.ToLower().Split(' ').GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());

            var uniqueWords = new HashSet<string>(words1.Keys.Concat(words2.Keys));

            double dotProduct = 0, magnitude1 = 0, magnitude2 = 0;

            foreach (var word in uniqueWords)
            {
                int freq1 = words1.TryGetValue(word, out int value1) ? value1 : 0;
                int freq2 = words2.TryGetValue(word, out int value2) ? value2 : 0;

                dotProduct += freq1 * freq2;
                magnitude1 += Math.Pow(freq1, 2);
                magnitude2 += Math.Pow(freq2, 2);
            }

            return magnitude1 == 0 || magnitude2 == 0 ? 0 : dotProduct / (Math.Sqrt(magnitude1) * Math.Sqrt(magnitude2)) * 100;
        }

        /// <summary>
        /// Levenshtein distance algorithm to calculate the difference between two strings.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        public static int LevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return t.Length;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int[,] d = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; i++)
                d[i, 0] = i;
            for (int j = 0; j <= t.Length; j++)
                d[0, j] = j;

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = s[i - 1] == t[j - 1] ? 0 : 1;

                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }

            return d[s.Length, t.Length];
        }
        /// <summary>
        /// Returns a randomly scrambled version of the given string.
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string? ScrambleString(this string str)
        {
            var scrambledString = str;
            char[] chars = scrambledString.ToCharArray();
            Random random = new();
            for (int i = 0; i < chars.Length; i++)
            {
                int RandomIndex = random.Next(0, chars.Length);
                (chars[i], chars[RandomIndex]) = (chars[RandomIndex], chars[i]);
            }
            return new string(chars);
        }

        /// <summary>
        /// Levenshtein similarity algorithm to calculate the similarity between two strings.
        /// </summary>
        /// <param name="s"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        public static double LevenshteinCompare(string s, string t)
        {
            var distance = LevenshteinDistance(s.ToLowerInvariant(), t.ToLowerInvariant());
            double similarity = 1.0 - (double)distance / Math.Max(s.Length, t.Length);
            if (double.IsNaN(similarity) || double.IsInfinity(similarity))
                return 0.0; // Handle edge cases
            return similarity;
        }

        /// <summary>
        /// Removes specified characters from a string.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="charsToRemove"></param>
        /// <returns></returns>
        public static string RemoveCharacters(string input, string[] charsToRemove)
        {
            foreach (var c in charsToRemove)
                input = input.Replace(c, string.Empty);
            return input;
        }

        /// <summary>
        /// Returns a list of substrings found within parentheses in the given string.
        /// </summary>
        /// <param name="String"></param>
        /// <returns></returns>
        public static List<string> GetSubstringsFromParentheses(string String)
        {
            var list = new List<String>();
            Regex regex = SubstringsInParenthesesRegex();

            foreach (Match match in regex.Matches(String))
            {
                list.Add(match.Value);
            }
            return list;
        }

        /// <summary>
        /// Converts a character to its corresponding number based on its position in the alphabet (A=1, B=2, ..., Z=26).
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public static int ConvertCharToNumber(char c)
        {
            int index = char.ToUpper(c) - 64;
            return index;

        }

        /// <summary>
        /// Returns an integer by stripping all non-numeric characters from the input string.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        public static int StripStringsFromNumber(this string input)
        {
            var stripped = StripNonDigitRegex().Replace(input, string.Empty);
            if (int.TryParse(stripped, out int result))
            {
                return result;
            }
            else
            {
                throw new FormatException("Input string is not a valid number.");
            }
        }

        [GeneratedRegex("(?<!^)([A-Z])")]
        private static partial Regex SplitCamelCaseRegex();
        [GeneratedRegex(@"\(([^()]+)\)*")]
        private static partial Regex SubstringsInParenthesesRegex();
        [GeneratedRegex(@"[^\d]")]
        private static partial Regex StripNonDigitRegex();
    }

}
