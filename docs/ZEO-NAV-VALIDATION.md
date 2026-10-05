# Zeo Nav 1.1.26 catalog validation

Validated October 4, 2026 against the installed Space Engineers Bin64. The release checkout built the Nav runtime, overlay and test projects in Release/net48 with no compiler errors. The first runtime/overlay builds reported only NuGet audit service reachability warnings; the test builds had zero warnings.

- 899 isolated flight/controller checks passed, including the observed high-speed center-of-mass correction pattern, world-bounds fallback, and fail-closed rejection when both position streams are implausible.
- 3,231 UI/settings/rendering assertions passed with a fresh temporary scratch directory. The renderer fixtures include hidden layout previews and alpha at 720p, 1080p and ultrawide.
- The catalog overlay ZIP contains only `ZeoNavOverlay.exe` and `ZeoNavOverlay.exe.config` at its root. Both files were rebuilt from the release source. Player settings, logs, game libraries and build caches are excluded.

| Asset | SHA-256 |
| --- | --- |
| ZeoNav.dll | `5a7b1902f0802c886e92d752ff226a89468d621c3b0807c02d837789fef4bc5f` |
| ZeoNavOverlay.zip | `a960f749015fdcb819979f2957aa37adb82e4bec4b4bbf598937eac1d0a3144a` |
| OwendB1-AutoDock-LICENSE.txt | `1126322e2cc8d165adc4c792eeb195717de2bcc7b39be1ce77959d78e87ef685` |

The 1.1.26 motion-source fix has not yet passed a live server route. The missing external HUD reported by another player was suspected to be fullscreen display mode, but their display mode, local monitor and overlay process have not yet been checked. A creative route and a Borderless Window HUD check should precede trusting this release on a live ship. The previously observed AMD graphics-device crash remains separately unresolved.

Publication does not change a running game. Pulsar needs a source refresh and complete game restart; verify `Zeo Nav 1.1.26 initialized` in `%APPDATA%/Pulsar/ZeoNav/zeonav.log` after switching. Keep exactly one Nav entry enabled. The catalog descriptor will pin the immutable source/assets commit and their hashes.
