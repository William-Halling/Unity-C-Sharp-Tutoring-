using System;
using System.Collections.Generic;
using System.Linq;

namespace RPG
{
        /**********************************************************************
        * Turn manager with initiative, rounds, effects ticking, and AI hooks.
        **********************************************************************/

    public sealed class Battle
    {
        private readonly List<PlayerData> _actors;
        private readonly ReplayRecorder   _recorder;
        private readonly IInitiative      _initiative;
        private readonly IEffectTicker    _effects;
        private readonly IRoundHooks      _hooks;
        private readonly TurnRunner       _turn;

        private int _round = 0;


        public Battle(IEnumerable<PlayerData> actors, ReplayRecorder recorder, IInitiative initiative, IEffectTicker effects, ITargetSelector selector, IActionDecider decider, IActionExecutor executor, IRoundHooks hooks = null)
        {
            _actors     = actors?.ToList() ?? new List<PlayerData>();
            _recorder   = recorder         ?? new ReplayRecorder();
            _initiative = initiative       ?? new DefaultInitiative();
            _effects    = effects          ?? new EffectTicker();
            _hooks      = hooks            ?? new NoopRoundHooks();


            _turn       = new TurnRunner(_effects, selector ?? new FirstLivingOpponentSelector(), 
                                         decider  ?? new HybridActionDecider(),
                                         executor ?? new CombatActionExecutor(), 
                                         _recorder);
        }


        public PlayerData? GetWinner()
        {
            var alive = _actors.Where(a => a.currentHP > 0f).ToList();


            return alive.Count == 1 ? alive[0] : null;
        }



        public void Run(bool oneWinnerRequired)
        {
            while (true)
            {
                StartRound();

                var order = InitiativeForLiving();


                foreach (var actor in order)
                {
                    if (!_turn.RunTurn(actor, _actors))
                    {
                        continue;
                    }


                    if (CheckImmediateWin(oneWinnerRequired))
                    {
                        return;
                    }
                }

                EndRound();


                if (CheckEnd(oneWinnerRequired))
                {
                    return;
                }
            }
        }



        private void StartRound()
        {
            _round++;

            Printer.DisplayData($"\n==== Round #{_round} ====");


            foreach (var a in _actors) 
            {
                a.ApplyModifiersThenRecalculate();
            }
            
            
            _hooks.BeforeRound(_round, _actors);
        }



        private IReadOnlyList<PlayerData> InitiativeForLiving()
        {
            var living = _actors.Where(a => a.currentHP > 0f);

            var order  = _initiative.Order(living, Mechanics.GetRng());


            if (Printer.Verbosity == LogVerbosity.Verbose)
            {
                Printer.DisplayData("Initiative order:");


                foreach (var a in order) 
                {
                    Console.WriteLine($"  - {a.name}");
                }
            }


            return order;
        }



        private bool CheckImmediateWin(bool oneWinnerRequired)
        {
            if (!oneWinnerRequired) 
            {
                return false;
            }


            return GetWinner() != null;
        }



        private void EndRound()
        {
            foreach (var a in _actors.Where(a => a.currentHP > 0f))
            {
                _effects.TickEnd(a);
            }


            _hooks.AfterRound(_round, _actors);


            Printer.DisplayHudSnapshot(_actors);
        }



        private bool CheckEnd(bool oneWinnerRequired)
        {
            var living = _actors.Count(a => a.currentHP > 0f);


            if (!oneWinnerRequired)
            {
                return living == 0 || living == _actors.Count;
            }


            return GetWinner() != null;
        }
    }
}
