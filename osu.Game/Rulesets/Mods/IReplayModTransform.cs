// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;

namespace osu.Game.Rulesets.Mods
{
    /// <summary>
    /// Allows a mod to alter the mod set used only when loading a replay.
    /// The supplied list contains cloned mods and must not mutate the saved score.
    /// </summary>
    public interface IReplayModTransform
    {
        void ApplyToReplayMods(IList<Mod> replayMods);
    }
}
