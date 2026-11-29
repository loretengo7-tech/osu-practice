// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Audio;
using osu.Game.Configuration;
using osu.Framework.Bindables;
using osu.Framework.Localisation;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// A local, unranked variable-speed practice mod.
    /// The game clock continues to represent beatmap time; only the rate at which it advances in real time changes.
    /// This means recorded replay frame timestamps remain on the original beatmap timeline.
    /// </summary>
    public class OsuModPracticeTimewarp : ModRateAdjust
    {
        public override string Name => "Practice Timewarp";
        public override string Acronym => "TW";
        public override ModType Type => ModType.DifficultyReduction;
        public override LocalisableString Description => "Adjust playback speed for local practice. Scores are always unranked.";

        // Always unranked, even when the speed is set to 1.00x.
        public override bool Ranked => false;

        [SettingSource("Playback rate", "Practice speed multiplier", SettingControlType = typeof(MultiplierSettingsSlider))]
        public override BindableNumber<double> SpeedChange { get; } = new BindableDouble(1.00)
        {
            MinValue = 0.25,
            MaxValue = 2.00,
            Precision = 0.01,
        };

        [SettingSource("Adjust pitch", "Adjust audio pitch along with playback speed")]
        public BindableBool AdjustPitch { get; } = new BindableBool();

        private readonly RateAdjustModHelper rateAdjustHelper;

        public OsuModPracticeTimewarp()
        {
            rateAdjustHelper = new RateAdjustModHelper(SpeedChange);
            rateAdjustHelper.HandleAudioAdjustments(AdjustPitch);
        }

        public override void ApplyToTrack(IAdjustableAudioComponent track)
        {
            rateAdjustHelper.ApplyToTrack(track);
        }
    }
}
