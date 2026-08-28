using System.Collections.Generic;

namespace Assassins_Creed_Saveslot_Converter.Converters
{
    public static class SaveConverterFactory
    {
        private static readonly Dictionary<string, ISaveSlotConverter> _converters = new()
        {
            { "AC2", new AC2SaveConverter() },
        };

        public static ISaveSlotConverter? GetConverter(string gameId) =>
            _converters.TryGetValue(gameId, out var c) ? c : null;
    }
}