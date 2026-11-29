// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;
using osu.Game.Rulesets.Osu.Mods;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// A clearly named, always-unranked practice variant of Relax.
    /// It assists clicking when the player aims/touches a hittable object, but does not move the cursor.
    /// </summary>
    public class OsuModPracticeClickAssist : OsuModRelax
    {
        public override string Name => "Practice Click Assist";
        public override string Acronym => "CA";
        public override LocalisableString Description => "Assist clicks when you aim or touch a hittable object. This does not move your cursor.";
        public override bool Ranked => false;
    }
}
