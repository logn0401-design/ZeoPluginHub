# Zeo Nav 1.1.27 catalog validation

Validated December 2, 2026 against the installed Space Engineers Bin64. The release checkout built the Nav runtime, overlay and test projects in Release/net48 with zero warnings and errors.

- 904 isolated flight/controller checks passed. Five new checks cover a cached 300 m/s ShipCore reading, a fresh 1,200 m/s route-start read, subsequent use of the new cap, and pilot override precedence.
- 3,231 UI/settings/rendering assertions passed with a fresh temporary scratch directory. The renderer fixtures include hidden layout previews and alpha at 720p, 1080p and ultrawide.
- The catalog overlay ZIP contains only `ZeoNavOverlay.exe` and `ZeoNavOverlay.exe.config` at its root. Both files were rebuilt from the release source. Player settings, logs, game libraries and build caches are excluded.

| Asset | SHA-256 |
| --- | --- |
| ZeoNav.dll | `720cb7f67d3f62fe1cd7383b1bbcad523dedb61eaa86522cf84a3c1f8cc7fd69` |
| ZeoNavOverlay.zip | `a063902ad988795c55a004c2234b347a5f9ec16fb2ce953d8bc072b3828398eb` |
| OwendB1-AutoDock-LICENSE.txt | `1126322e2cc8d165adc4c792eeb195717de2bcc7b39be1ce77959d78e87ef685` |

The speed-cap fix has not yet passed a live server route. It bypasses Nav's cache on route start and shortens the ordinary cache from 0.75 to 0.25 seconds; it cannot force ShipCore's server to publish a newer client replica. The 1.1.26 motion-source fix also lacks a controlled live server proof. A creative route should check the `ROUTE SPEED CAP` and `SPEED CAP UPDATE` log entries against ShipCore's own speed display at the same time. The missing external HUD report and previously observed AMD graphics-device crash remain separately unresolved.

Publication does not change a running game. Pulsar needs a source refresh and complete game restart; verify `Zeo Nav 1.1.27 initialized` in `%APPDATA%/Pulsar/ZeoNav/zeonav.log` after switching. Keep exactly one Nav entry enabled. The catalog descriptor will pin the immutable source/assets commit and their hashes.
