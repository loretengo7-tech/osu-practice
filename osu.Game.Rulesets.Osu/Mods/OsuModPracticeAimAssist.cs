// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// An explicitly unranked practice wrapper around the target-magnet behaviour.
    /// Hit objects drift toward the cursor; the cursor itself is not moved.
    /// </summary>
    public class OsuModPracticeAimAssist : OsuModMagnetised
    {
        public override string Name => "Practice Aim Assist";
        public override string Acronym => "AA";
        public override LocalisableString Description => "Practice target magnet: hit objects drift toward your cursor. Always unranked.";
        public override bool Ranked => false;
    }
}
