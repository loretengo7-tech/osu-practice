// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using osu.Framework.Bindables;
using osu.Game.Configuration;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// A clearly named, always-unranked practice variant of Relax.
    /// It assists clicking when the player aims/touches a hittable object, but does not move the cursor.
    /// This practice-only variant can be combined with Autopilot.
    /// </summary>
    public class OsuModPracticeClickAssist : OsuModRelax
    {
        public override string Name => "Practice Click Assist";
        public override string Acronym => "CA";
        public override LocalisableString Description => "Assist clicks when you aim or touch a hittable object. This does not move your cursor.";
        public override bool Ranked => false;

        [SettingSource("Click intensity", "100% uses the normal Relax hit window; lower values require more precise timing.")]
        public BindableFloat Intensity { get; } = new BindableFloat(100)
        {
            MinValue = 0,
            MaxValue = 100,
            Precision = 1,
        };

        protected override float ClickAssistIntensity => Intensity.Value;

        public override Type[] IncompatibleMods =>
            base.IncompatibleMods.Where(mod => mod != typeof(OsuModAutopilot)).ToArray();
    }
}
