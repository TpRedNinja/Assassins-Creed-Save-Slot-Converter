namespace Assassins_Creed_Saveslot_Converter.Converters
{
    public interface ISaveSlotConverter
    {
        /// <summary>True if this file looks like a save format this converter understands.</summary>
        bool IsSupportedFormat(byte[] data);

        /// <summary>The slot this save currently belongs to (1-based, e.g. 1/2/3). Returns -1 if unknown/invalid.</summary>
        int GetCurrentSlot(byte[] data);

        /// <summary>Returns a new byte array with the slot marker rewritten to target the given slot.</summary>
        byte[] ConvertToSlot(byte[] data, int targetSlot);
    }
}