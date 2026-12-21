using System.Collections.Generic;

namespace ThreadsOfVengeance.Playtest
{
    // What a check can ask about the game while a scenario plays.
    public interface IReadings
    {
        IEnumerable<string> Known { get; }

        // False when nothing by that name has been seen. A text reading sets text; a number leaves it null.
        // function is null for the current value, or one of Expression.Functions.
        bool TryRead(string function, string name, out float number, out string text);
    }
}
