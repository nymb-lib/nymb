using System.Globalization;

namespace Nymb.Extensions;

internal static class StringExtensions
{
    extension(string str)
    {
        /// <summary>
        ///     Gets the zero-based index of the grapheme cluster containing the UTF-16 code unit at
        ///     <paramref name="charIndex" />.
        /// </summary>
        /// <param name="charIndex">A zero-based UTF-16 character index.</param>
        /// <returns>
        ///     The zero-based grapheme-cluster index, or -1 if the string is null or empty, or the index is outside the string.
        /// </returns>
        /// <example>
        ///     <code>
        /// string text = "A😀B";
        /// int graphemeClusterIndex = text.GetGraphemeClusterIndex(2);
        /// // returns 1
        /// </code>
        ///     Index 2 is inside the emoji. It belongs to the second grapheme cluster.
        /// </example>
        internal int GetGraphemeClusterIndex(int charIndex)
        {
            if (string.IsNullOrEmpty(str) || charIndex < 0 || charIndex >= str.Length)
                return -1;

            var startIndexOfGraphemeClusterStart = 0;
            var graphemeClusterIndex = 0;

            while (startIndexOfGraphemeClusterStart < str.Length)
            {
                var graphemeClusterLength =
                    StringInfo.GetNextTextElementLength(str.AsSpan(startIndexOfGraphemeClusterStart));
                if (charIndex < startIndexOfGraphemeClusterStart + graphemeClusterLength)
                    return graphemeClusterIndex;

                startIndexOfGraphemeClusterStart += graphemeClusterLength;
                graphemeClusterIndex++;
            }

            return -1;
        }
    }
}
