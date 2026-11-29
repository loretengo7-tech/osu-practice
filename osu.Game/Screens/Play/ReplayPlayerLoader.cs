// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using System.Collections.Generic;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Osu.Mods;
using osu.Framework.Screens;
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
            // These are replay-only options stored with the original score. Work on cloned
            // mods so the saved score's original mod list is not edited by replay playback.
            var replayMods = Score.Mods.Select(mod => mod.DeepClone()).ToList();

            bool hiddenReplay = replayMods.RemoveAll(mod => mod is OsuModPracticeReplayHidden) > 0;
            bool replayDoubleTime = replayMods.RemoveAll(mod => mod is OsuModPracticeReplayDoubleTime) > 0;

            // Replay DT only replaces Practice Timewarp when Timewarp was part of the original
            // play. Without it, the marker is removed and the replay remains unchanged.
            bool hasPracticeTimewarp = replayMods.Any(mod => mod is OsuModPracticeTimewarp);

            if (replayDoubleTime && hasPracticeTimewarp)
            {
                replayMods.RemoveAll(mod => mod is OsuModPracticeTimewarp);
                replayMods.Add(new OsuModDoubleTime());
            }

            // Apply the engine's standard Hidden implementation to the replay only.
            if (hiddenReplay && !replayMods.Any(mod => mod is OsuModHidden))
                replayMods.Add(new OsuModHidden());

            Mods.Value = replayMods;
            Ruleset.Value = Score.Ruleset;

            base.OnEntering(e);
        }
    }
}
