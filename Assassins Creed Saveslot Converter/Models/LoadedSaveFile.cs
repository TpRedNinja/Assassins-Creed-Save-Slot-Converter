using System.IO;

namespace Assassins_Creed_Saveslot_Converter.Models
{
    public class LoadedSaveFile
    {
        public string FilePath { get; }
        public int CurrentSlot { get; }

        public LoadedSaveFile(string filePath, int currentSlot)
        {
            FilePath = filePath;
            CurrentSlot = currentSlot;
        }

        public override string ToString()
        {
            string slotText = CurrentSlot > 0 ? $"Slot {CurrentSlot}" : "unknown/unsupported format";
            return $"{Path.GetFileName(FilePath)}   —   ({slotText})   —   {FilePath}";
        }
    }
}