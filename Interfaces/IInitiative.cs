using System.Collections.Generic;

namespace RPG
{
    public interface IInitiative
    {
        IReadOnlyList<PlayerData> Order(IEnumerable<PlayerData> actors, IRng rng);
    }
}