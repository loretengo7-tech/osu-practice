// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// A replay-only marker. It has no gameplay effect; ReplayPlayerLoader converts
    /// Practice Timewarp to standard Double Time when both are present in the replay.
    /// </summary>
    public class OsuModPracticeReplayDoubleTime : Mod, IApplicableMod, IReplayModTransform
    {
        public override string Name => "Replay DT";
        public override string Acronym => "RDT";
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => "Play a Timewarp replay back with standard Double Time.";
        public override bool Ranked => false;

        public void ApplyToReplayMods(IList<Mod> replayMods)
        {
            bool hasPracticeTimewarp = replayMods.Any(mod => mod is OsuModPracticeTimewarp);
            replayMods.Remove(this);

            if (!hasPracticeTimewarp)
                return;

            for (int i = replayMods.Count - 1; i >= 0; i--)
            {
                if (replayMods[i] is OsuModPracticeTimewarp)
                    replayMods.RemoveAt(i);
            }

            if (!replayMods.Any(mod => mod is OsuModDoubleTime))
                replayMods.Add(new OsuModDoubleTime());
        }
    }
}
