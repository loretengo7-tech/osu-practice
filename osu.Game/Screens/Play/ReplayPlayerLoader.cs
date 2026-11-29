// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using osu.Framework.Screens;
using osu.Game.Rulesets.Mods;
using osu.Game.Scoring;

namespace osu.Game.Screens.Play
{
    public partial class ReplayPlayerLoader : PlayerLoader
    {
        public readonly ScoreInfo Score;

        public ReplayPlayerLoader(Score score)
            : base(() => new ReplayPlayer(score))
        {
            if (score.Replay == null)
                throw new ArgumentException($"{nameof(score)} must have a non-null {nameof(score.Replay)}.", nameof(score));

            Score = score.ScoreInfo;
            WindowShouldBeActiveForGameplayStart = false;
        }

        public override void OnEntering(ScreenTransitionEvent e)
        {
            // Replay-only marker mods transform a cloned mod list. The core loader does not
            // depend on ruleset-specific mod classes, and the saved score remains untouched.
            var replayMods = Score.Mods.Select(mod => mod.DeepClone()).ToList();

            foreach (var replayTransform in replayMods.OfType<IReplayModTransform>().ToArray())
                replayTransform.ApplyToReplayMods(replayMods);

            Mods.Value = replayMods.ToArray();
            Ruleset.Value = Score.Ruleset;

            base.OnEntering(e);
        }
    }
}
