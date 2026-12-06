using System;
using System.Text;

namespace Assassins_Creed_Saveslot_Converter.Converters
{
    public class AC2SaveConverter : ISaveSlotConverter
    {
        private static readonly byte[] Marker = Encoding.Unicode.GetBytes("ACII ");

        // The save also stores the slot (0-based) as an int32 property inside the data section:
        // property hash 76 08 55 28, 6 zero bytes, type bytes 07 00 0B, then the int32 value.
        // The game reads this one as well, so it has to match the header digit.
        private static readonly byte[] SlotPropertyHash = { 0x76, 0x08, 0x55, 0x28 };
        private static readonly byte[] SlotPropertyType = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x07, 0x00, 0x0B };

        public bool IsSupportedFormat(byte[] data)
        {
            return IndexOf(data, Marker) >= 0;
        }

        public int GetCurrentSlot(byte[] data)
        {
            int markerIndex = IndexOf(data, Marker);
            if (markerIndex < 0) return -1;

            // Prefer the slot value stored in the data section (what ACViewer shows as savegameid)
            int dataSlotOffset = FindDataSlotOffset(data, markerIndex);
            if (dataSlotOffset >= 0)
            {
                int value = BitConverter.ToInt32(data, dataSlotOffset);
                if (value >= 0) return value + 1; // 0-based in the file, 1-based here
            }

            // Fall back to the header digit if the data property isn't there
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

            // Patch the slot value stored in the data section (same length, so done on a copy first)
            data = (byte[])data.Clone();
            int dataSlotOffset = FindDataSlotOffset(data, markerIndex);
            if (dataSlotOffset >= 0)
            {
                byte[] value = BitConverter.GetBytes(targetSlot - 1);
                if (!BitConverter.IsLittleEndian) Array.Reverse(value);
                Buffer.BlockCopy(value, 0, data, dataSlotOffset, 4);
            }

            var (start, end, _) = ReadDigitToken(data, markerIndex);

            byte[] newDigitBytes = Encoding.Unicode.GetBytes(targetDigit);
            int afterLength = data.Length - end;

            byte[] result = new byte[start + newDigitBytes.Length + afterLength];

            Buffer.BlockCopy(data, 0, result, 0, start);                                   // everything before the digit
            Buffer.BlockCopy(newDigitBytes, 0, result, start, newDigitBytes.Length);        // the new digit
            Buffer.BlockCopy(data, end, result, start + newDigitBytes.Length, afterLength); // everything after the digit

            return result;
        }

        /// <summary>Offset of the int32 slot value in the data section, or -1 if not found.</summary>
        private static int FindDataSlotOffset(byte[] data, int searchFrom)
        {
            int length = SlotPropertyHash.Length + SlotPropertyType.Length + 4;
            for (int i = searchFrom; i <= data.Length - length; i++)
            {
                bool match = true;
                for (int j = 0; j < SlotPropertyHash.Length && match; j++)
                    if (data[i + j] != SlotPropertyHash[j]) match = false;
                for (int j = 0; j < SlotPropertyType.Length && match; j++)
                    if (data[i + SlotPropertyHash.Length + j] != SlotPropertyType[j]) match = false;
                if (match) return i + SlotPropertyHash.Length + SlotPropertyType.Length;
            }
            return -1;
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