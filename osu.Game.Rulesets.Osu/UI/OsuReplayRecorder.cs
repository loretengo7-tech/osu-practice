// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Game.Rulesets.Osu.Replays;
using osu.Game.Rulesets.Replays;
using osu.Game.Rulesets.UI;
using osu.Game.Scoring;
using osu.Game.Screens.Play;
using osuTK;

namespace osu.Game.Rulesets.Osu.UI
{
    public partial class OsuReplayRecorder : ReplayRecorder<OsuAction>
    {
        [Resolved]
        private IGameplayClock gameplayClock { get; set; } = null!;

        public OsuReplayRecorder(Score score)
            : base(score)
        {
        }

        /// <summary>
        /// Record against the gameplay/beatmap clock, not wall-clock time.
        /// Rate-adjust mods change how quickly this clock advances in real time, but its values
        /// remain on the original beatmap timeline. Replays therefore play back at 1x by default
        /// even when the original practice run used a different rate.
        /// </summary>
        protected override ReplayFrame HandleFrame(Vector2 mousePosition, List<OsuAction> actions, ReplayFrame previousFrame)
            => new OsuReplayFrame(gameplayClock.CurrentTime, mousePosition, actions.ToArray());
    }
}
