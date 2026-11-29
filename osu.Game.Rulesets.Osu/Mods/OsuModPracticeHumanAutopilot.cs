// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.StateChanges;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Osu.Objects;
using osu.Game.Rulesets.Osu.Replays;
using osu.Game.Rulesets.Osu.UI;
using osu.Game.Rulesets.UI;
using osuTK;

namespace osu.Game.Rulesets.Osu.Mods
{
    /// <summary>
    /// A local, always-unranked autopilot variant that interpolates generated cursor
    /// frames with eased movement rather than snapping from frame to frame.
    /// </summary>
    public class OsuModPracticeHumanAutopilot : OsuModAutopilot
    {
        public override string Name => "Practice Humanized Autopilot";
        public override string Acronym => "HA";
        public override IconUsage? Icon => OsuIcon.ModAutopilot;
        public override LocalisableString Description => "Practice autopilot with smooth, eased cursor movement. Always unranked.";
        public override bool Ranked => false;

        [SettingSource("Movement smoothing", "Higher values use a more gradual ease-in/ease-out movement.")]
        public BindableFloat MovementSmoothing { get; } = new BindableFloat(65)
        {
            MinValue = 0,
            MaxValue = 100,
            Precision = 1,
        };

        public override void Update(Playfield playfield)
        {
            if (replayFrames == null || replayFrames.Count == 0)
                return;

            if (replayFrames.Count == 1)
            {
                new MousePositionAbsoluteInput { Position = playfield.ToScreenSpace(replayFrames[0].Position) }.Apply(inputManager.CurrentState, inputManager);
                return;
            }

            double time = playfield.Clock.CurrentTime;

            if (time <= replayFrames[0].Time)
            {
                new MousePositionAbsoluteInput { Position = playfield.ToScreenSpace(replayFrames[0].Position) }.Apply(inputManager.CurrentState, inputManager);
                return;
            }

            while (currentFrame < replayFrames.Count - 2 && replayFrames[currentFrame + 1].Time < time)
                currentFrame++;

            if (currentFrame >= replayFrames.Count - 1)
            {
                new MousePositionAbsoluteInput { Position = playfield.ToScreenSpace(replayFrames[replayFrames.Count - 1].Position) }.Apply(inputManager.CurrentState, inputManager);
                return;
            }

            OsuReplayFrame from = replayFrames[currentFrame];
            OsuReplayFrame to = replayFrames[currentFrame + 1];
            double duration = to.Time - from.Time;
            float progress = duration <= 0 ? 1 : (float)Math.Clamp((time - from.Time) / duration, 0, 1);

            // Smoothstep gives a deterministic ease-in/ease-out without adding random jitter.
            float eased = progress * progress * (3 - 2 * progress);
            float smoothing = MovementSmoothing.Value / 100f;
            eased = progress + (eased - progress) * smoothing;

            Vector2 position = from.Position + (to.Position - from.Position) * eased;
            new MousePositionAbsoluteInput { Position = playfield.ToScreenSpace(position) }.Apply(inputManager.CurrentState, inputManager);
        }
    }
}
