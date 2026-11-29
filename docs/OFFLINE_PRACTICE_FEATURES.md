# Offline practice features

This fork adds two osu!standard practice mods:

- **Practice Click Assist (CA)**: based on osu!lazer's Relax input logic. It assists clicks when the player aims/touches a hittable object; it does not move the cursor. It is always unranked.
- **Practice Timewarp (TW)**: adjustable 0.25x–2.00x playback rate, with optional pitch adjustment. It is always unranked.

The replay recorder explicitly stores frames using `IGameplayClock.CurrentTime`, which is the beatmap/gameplay timeline rather than wall-clock time. Rate-adjust mods change how quickly that timeline advances in real time; they do not scale the stored replay timestamps. Replays can therefore be watched at normal speed after a timewarped practice run.

## Use on iOS

1. Open osu!standard's mod selection before starting a local beatmap.
2. Enable **Practice Click Assist (CA)** to use the aim/touch-triggered click assist.
3. Enable **Practice Timewarp (TW)** and set the desired playback rate.
4. Finish the practice run. The score is unranked.
5. Open the replay. Replay playback defaults to 1.00x; the replay settings slider can change viewing speed independently.

These are local practice aids. They do not provide an online-ban bypass or alter online account status.

## iOS build

The `ios-practice-ipa.yml` workflow builds the iOS arm64 app on a macOS runner and uploads the IPA as a workflow artifact. The artifact is unsigned when no Apple signing credentials are supplied; installing on a device requires signing with a valid personal/team certificate and provisioning profile.
