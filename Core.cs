using System;

namespace RPG
{
    class Program
    {
            /**********************************************************************
             * Entry: build actors, init RNG, reset, and run the combat loop.
             **********************************************************************/
static void Main(string[] args)
        {
            // Deterministic runs? Use new SeededRng(12345)
            Mechanics.SetRng(new DefaultRng());

            // Optional: load rules from JSON (fallback to defaults if missing)
            // RulesProvider.TryLoadFromJson("rules.json");



            // ------ create party & enemies ------
            var player = new PlayerData
            {
                name    = "Jeff the shark",
                baseCon = 6969f,
                baseDex = 999f,
                baseDef = 120f,
                baseStr = 9000f
            };


            var goblin = new PlayerData
            {
                name    = "Magik",
                baseCon = 4f,
                baseDex = 69f,
                baseDef = 40f,
                baseStr = 69f
            };

            Setup.ResetStats(player);
            Setup.ResetStats(goblin);


                // Add sample status effects at start (demo)
                // goblin starts bleeding to showcase per-turn ticks
            goblin.Effects.Add(new Bleed(turns: 3, dmgPerTurn: 4f));

                // player has a tiny regen to showcase mixed effects
            player.Effects.Add(new Regeneration(turns: 2, healPerTurn: 3f));



                // Optional: demo simple gear modifiers (flat test)
            player.Modifiers.Add(new FlatDefBonus(1.5f));  // boosts defense
            player.Modifiers.Add(new FlatStrBonus(1.0f));  // boosts strength
            player.RecalculateDerivedStats();               // apply changes (no refill)


                // Recorder + verbosity
            var recorder  = new ReplayRecorder();
            Printer.Verbosity = LogVerbosity.Normal; // Quiet | Normal | Verbose


                // Multi-actor battle
            var actors = new List<PlayerData> { player, goblin };

            var battle = new Battle(actors, recorder, new DefaultInitiative());

            battle.Run(oneWinnerRequired: true);


                // Print outcome + replay (compact)
            Printer.DisplayData("\n=== Battle Over ===");
            var winner = battle.GetWinner();
            Printer.DisplayData(winner != null ? $"{winner.name} wins!" : "No winner (draw).");



            Printer.DisplayData("\n=== Replay (compact) ===");
            Printer.PrintReplay(recorder);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n(press any key to exit)");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
