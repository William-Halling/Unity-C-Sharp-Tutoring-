using System.Collections.Generic;
using System.Linq;


namespace RPG
{
    public sealed class DefaultInitiative : IInitiative
    {
        public IReadOnlyList<PlayerData> Order(IEnumerable<PlayerData> actors, IRng rng)
        {
            return actors
                .Select(a => (a, roll: rng.Next(1, 21) + a.totalDex))
                .OrderByDescending(x => x.roll)

            
                .ThenByDescending(x => x.a.totalDex)
                .ThenByDescending(_ => rng.Next(0, 1000))


                .Select(x => x.a)
                .ToList();
        }
    }
}