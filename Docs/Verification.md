# Verification record

26 December 2026 · Unity 6000.0.85f2 · Built-in Render Pipeline

| Check | Result |
|---|---|
| Project import | Unity resolved the packages, imported the assets and saved Assets/Station/Helio.unity as build scene 0. |
| Scene validation | CheckStation.Run passed in the Unity Editor. It checks nine cells, three gate clips, nine beam triggers, five bones, Animator, linear color, the camera, mesh counts, curve closure, shader errors and UV count. |
| Lighting | Unity generated LightingData.asset and two reflection cubemaps under Assets/Station/Helio. |
| Blender | Reimported Ion.fbx into Blender 4.3.2. Measured 168 vertices, 158 nonzero-area faces and dimensions near 0.70 × 1.42 × 0.70. UV coordinates fall in the unit square. Check overlap and stretch visually. |
| Windows | The 64-bit Windows build succeeded. Its ZIP passed the CRC check and contains the executable, runtime and data folder. |
| Scripted run | The Windows test collected nine cells and logged three sector checkpoints using a virtual keyboard. A visible capture confirmed the EVACUATED screen at 76.8 seconds of mission time. The demo plays 15 captured frames per game second at 10 frames per video second. It does not establish a typical human completion time. |
| Browser preview | The earlier standalone Three.js preview has separate code and cannot validate WebGL performance. |

## Repeating the tests

Select Helio → Validate station in the Editor. Run the desktop executable normally for manual testing. The optional -flightTest argument sends in-game events to an isolated simulated keyboard and saves frames in FlightTest next to the executable. Run this only from a writable copy with enough free space. The argument is absent during ordinary play.

Verify laser damage, a wrong digit, loss on timeout and restart by hand. Record realistic first-play duration, loading time and minimum FPS per browser. Keep the Animation window keyframe work, individual authorship review and student contribution history separate from automated checks.


Unity WebGL compiled successfully. Chrome opened the start menu and entered the Dock on a local HTTP server. Initial full-resolution samples fell below 30 FPS. The public page uses a reduced render scale by default.

## Version 1.1

Both Windows input simulations completed all three sectors and evacuated. Full Mission took 183.68 simulated seconds with -flightTest -fullRoute -nographics. Quick Run took 78.70 simulated seconds with -flightTest. These times do not measure a first-time human player.

The local WebGL Balanced build reached Dock with 420 seconds on the clock. A two-second sample in the in-app browser on an RTX 3060 Laptop GPU recorded 144 draw frames per second. The first draw took 1.35 seconds on localhost. Earlier Chrome tests fell below 30 FPS even on a blank WebGL control. Sustained performance in Chrome remains unverified.
