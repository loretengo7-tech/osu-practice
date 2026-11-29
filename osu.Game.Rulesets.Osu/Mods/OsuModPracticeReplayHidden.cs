// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// A replay-only marker. It has no gameplay effect; ReplayPlayerLoader replaces it
    /// with the standard Hidden mod when loading a replay.
    /// </summary>
    public class OsuModPracticeReplayHidden : Mod, IApplicableMod, IReplayModTransform
    {
        public override string Name => "Hidden Replay";
        public override string Acronym => "HRe";
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => "Apply the standard Hidden visual effect only while watching a replay.";
        public override bool Ranked => false;

        public void ApplyToReplayMods(IList<Mod> replayMods)
        {
            replayMods.Remove(this);

            if (!replayMods.Any(mod => mod is OsuModHidden))
                replayMods.Add(new OsuModHidden());
        }
    }
}
