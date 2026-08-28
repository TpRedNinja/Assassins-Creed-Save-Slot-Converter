using System;
using System.Text;

namespace Assassins_Creed_Saveslot_Converter.Converters
{
    public class AC2SaveConverter : ISaveSlotConverter
    {
        private static readonly byte[] Marker = Encoding.Unicode.GetBytes("ACII ");

        public bool IsSupportedFormat(byte[] data)
        {
            return IndexOf(data, Marker) >= 0;
        }

        public int GetCurrentSlot(byte[] data)
        {
            int markerIndex = IndexOf(data, Marker);
            if (markerIndex < 0) return -1;

            var (_, _, digitStr) = ReadDigitToken(data, markerIndex);

            if (int.TryParse(digitStr, out int digit))
                return digit + 1; // internal digit is 0-based (0/1/2), slot numbers are 1-based (1/2/3)

            return -1;
        }

        public byte[] ConvertToSlot(byte[] data, int targetSlot)
        {
            int markerIndex = IndexOf(data, Marker);
            if (markerIndex < 0)
                throw new InvalidOperationException("Not a recognized AC2 save - marker not found.");

            string targetDigit = (targetSlot - 1).ToString();

            var (start, end, _) = ReadDigitToken(data, markerIndex);

            byte[] newDigitBytes = Encoding.Unicode.GetBytes(targetDigit);
            int afterLength = data.Length - end;

            byte[] result = new byte[start + newDigitBytes.Length + afterLength];

            Buffer.BlockCopy(data, 0, result, 0, start);                                   // everything before the digit
            Buffer.BlockCopy(newDigitBytes, 0, result, start, newDigitBytes.Length);        // the new digit
            Buffer.BlockCopy(data, end, result, start + newDigitBytes.Length, afterLength); // everything after the digit

            return result;
        }

        private static (int start, int end, string text) ReadDigitToken(byte[] bytes, int markerIndex)
        {
            int start = markerIndex + Marker.Length;
            int pos = start;
            var sb = new StringBuilder();

            while (pos + 1 < bytes.Length)
            {
                char c = (char)bytes[pos];
                byte hi = bytes[pos + 1];
                if (hi != 0) break;

                if (sb.Length == 0 && c == '-')
                    sb.Append(c);
                else if (c >= '0' && c <= '9')
                    sb.Append(c);
                else
                    break;

                pos += 2;
            }

            return (start, pos, sb.ToString());
        }

        private static int IndexOf(byte[] haystack, byte[] needle)
        {
            for (int i = 0; i <= haystack.Length - needle.Length; i++)
            {
                bool match = true;
                for (int j = 0; j < needle.Length; j++)
                {
                    if (haystack[i + j] != needle[j]) { match = false; break; }
                }
                if (match) return i;
            }
            return -1;
        }
    }
}