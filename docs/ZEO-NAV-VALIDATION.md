# Zeo Nav 1.1.28 catalog validation

Validated December 3, 2026 against the installed Space Engineers Bin64. The release checkout built the Nav runtime, overlay, flight tests and UI tests in Release/net48 with zero warnings and errors. Pulsar's installed compiler accepted the updated loader.

- 912 isolated flight/controller checks passed. New cases cover the RTS handshake, live RTS cap changes, ShipCore's nominal 300 m/s no-core value, a real lower active-core limit, an ungoverned RTS grid, and the SDX2 50,000 m/s fallback.
- 3,231 UI/settings/rendering assertions passed in a disposable scratch directory.
- The catalog overlay ZIP contains only `ZeoNavOverlay.exe` and `ZeoNavOverlay.exe.config` at its root. Both files were rebuilt from the release source. Player settings, logs, game libraries and build caches are excluded.

| Asset | SHA-256 |
| --- | --- |
| ZeoNav.dll | `B0918BF51CEF472A00152CEB64AF801E08225B6AF93C92BADD4CA0FFA173B825` |
| ZeoNavOverlay.zip | `FC696F55BFC2A6F555AA62978C652AEC859306B9D36EF5239DC984C644A70AEB` |
| OwendB1-AutoDock-LICENSE.txt | `1126322e2cc8d165adc4c792eeb195717de2bcc7b39be1ce77959d78e87ef685` |

Korny's submitted log showed Nav reading ShipCore's 300 m/s on the same grid while manual ship motion exceeded 4,300 m/s. The local SDX2 game log shows Relative Top Speed loaded. Its installed API exposes `IsGoverned` and `GetEffectiveSpeedCeiling` for the physical group. This supports a nominal ShipCore value as the cause, but the mate's live mod/API state still needs a route check. The 1.1.26 motion-source fix, missing external HUD report and earlier AMD graphics-device crash remain separately unverified or unresolved.

Publication does not change a running game. Pulsar needs a source refresh and complete game restart; verify `Zeo Nav 1.1.28 initialized` and `RTS API READY` in `%APPDATA%/Pulsar/ZeoNav/zeonav.log`. On Start Route, `ROUTE SPEED CAP` should name `RTS API` and a value above 300 m/s where applicable. With no RTS value and no active ShipCore, Nav uses the assumed 50,000 m/s SDX2 default. This release has not been flown in game and does not change the separate high-speed motion disagreement abort. Keep exactly one Nav entry enabled. The catalog descriptor pins the immutable source/assets commit and their hashes.
