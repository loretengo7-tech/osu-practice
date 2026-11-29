// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Bindables;
using osu.Framework.Input.StateChanges;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Osu.Objects;
using osu.Game.Rulesets.Osu.Objects.Drawables;
using osu.Game.Rulesets.Osu.UI;
using osu.Game.Rulesets.UI;
using osu.Game.Screens.Play;
using osuTK;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// Soft cursor assistance for local, unranked practice.
    /// When the player's cursor is already near an upcoming object, gently nudges it toward that object.
    /// </summary>
    public class OsuModPracticeAimAssist : Mod, IUpdatableByPlayfield, IApplicableToDrawableRuleset<OsuHitObject>
    {
        public override string Name => "Practice Aim Assist";
        public override string Acronym => "AA";
        public override ModType Type => ModType.Automation;
        public override LocalisableString Description => "Gently guides your cursor toward nearby upcoming objects. Local practice only.";
        public override bool Ranked => false;

        [SettingSource("Assist strength", "How strongly the cursor is nudged toward a nearby object", SettingControlType = typeof(MultiplierSettingsSlider))]
        public BindableNumber<double> Strength { get; } = new BindableDouble(0.35)
        {
            MinValue = 0.05,
            MaxValue = 1.00,
            Precision = 0.05,
        };

        private const float ASSIST_RADIUS = 125;
        private const double LOOK_AHEAD = 300;

        private OsuInputManager inputManager = null!;

        public void ApplyToDrawableRuleset(DrawableRuleset<OsuHitObject> drawableRuleset)
        {
            inputManager = ((DrawableOsuRuleset)drawableRuleset).KeyBindingInputManager;
        }

        public void Update(Playfield playfield)
        {
            double time = playfield.Clock.CurrentTime;
            Vector2 cursor = inputManager.CurrentState.Mouse.Position;

            DrawableOsuHitObject? target = playfield.HitObjectContainer.AliveObjects
                .OfType<DrawableOsuHitObject>()
                .Where(h => !h.IsHit && h.HitObject.StartTime >= time - 35 && h.HitObject.StartTime <= time + LOOK_AHEAD)
                .OrderBy(h => Vector2.DistanceSquared(cursor, playfield.ToScreenSpace(h.HitObject.Position)))
                .FirstOrDefault();

            if (target == null)
                return;

            Vector2 targetPosition = playfield.ToScreenSpace(target.HitObject.Position);
            Vector2 delta = targetPosition - cursor;

            if (delta.Length > ASSIST_RADIUS)
                return;

            Vector2 assistedPosition = cursor + delta * (float)Strength.Value;
            new MousePositionAbsoluteInput { Position = assistedPosition }.Apply(inputManager.CurrentState, inputManager);
        }
    }
}
