// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Osu.Mods;

namespace osu.Game.Rulesets.Osu.Tests.Mods
{
    [TestFixture]
    public class TestPracticeReplayModTransforms
    {
        [Test]
        public void HiddenReplayAppliesStandardHiddenOnlyToReplayModList()
        {
            var mods = new List<Mod>
            {
                new OsuModPracticeReplayHidden()
            };

            ((IReplayModTransform)mods[0]).ApplyToReplayMods(mods);

            Assert.That(mods.Any(mod => mod is OsuModHidden), Is.True);
            Assert.That(mods.Any(mod => mod is OsuModPracticeReplayHidden), Is.False);
        }

        [Test]
        public void ReplayDtReplacesTimewarpWithStandardDoubleTime()
        {
            var timewarp = new OsuModPracticeTimewarp();
            timewarp.SpeedChange.Value = 0.25;

            var mods = new List<Mod>
            {
                timewarp,
                new OsuModPracticeReplayDoubleTime()
            };

            ((IReplayModTransform)mods[1]).ApplyToReplayMods(mods);

            Assert.That(mods.Any(mod => mod is OsuModPracticeTimewarp), Is.False);
            Assert.That(mods.Any(mod => mod is OsuModDoubleTime), Is.True);
            Assert.That(mods.Any(mod => mod is OsuModPracticeReplayDoubleTime), Is.False);
        }

        [Test]
        public void ReplayDtWithoutTimewarpDoesNotForceDoubleTime()
        {
            var mods = new List<Mod>
            {
                new OsuModPracticeReplayDoubleTime()
            };

            ((IReplayModTransform)mods[0]).ApplyToReplayMods(mods);

            Assert.That(mods.Any(mod => mod is OsuModDoubleTime), Is.False);
            Assert.That(mods, Is.Empty);
        }

        [Test]
        public void HiddenReplayAndReplayDtCanBeAppliedTogether()
        {
            var timewarp = new OsuModPracticeTimewarp();
            timewarp.SpeedChange.Value = 0.25;

            var mods = new List<Mod>
            {
                timewarp,
                new OsuModPracticeReplayHidden(),
                new OsuModPracticeReplayDoubleTime()
            };

            foreach (var transform in mods.OfType<IReplayModTransform>().ToArray())
                transform.ApplyToReplayMods(mods);

            Assert.That(mods.Any(mod => mod is OsuModHidden), Is.True);
            Assert.That(mods.Any(mod => mod is OsuModDoubleTime), Is.True);
            Assert.That(mods.Any(mod => mod is OsuModPracticeTimewarp), Is.False);
            Assert.That(mods.Any(mod => mod is IReplayModTransform), Is.False);
        }

        [Test]
        public void TimewarpRateIsPreservedWhenReplayDtIsNotSelected()
        {
            var timewarp = new OsuModPracticeTimewarp();
            timewarp.SpeedChange.Value = 0.25;

            var mods = new List<Mod> { timewarp };

            Assert.That(mods.OfType<OsuModPracticeTimewarp>().Single().SpeedChange.Value, Is.EqualTo(0.25));
            Assert.That(mods.Any(mod => mod is OsuModDoubleTime), Is.False);
        }
    }
}
