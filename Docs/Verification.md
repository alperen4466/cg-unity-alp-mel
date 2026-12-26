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

## Public build and capture checks, 27 December 2026

- Chrome, public Lite URL, Dock, F3 overlay. Two readings of 2 and 4 FPS fell below the 30 FPS target. The earlier blank control also ran slowly. The cause remains unknown.
- Edge InPrivate loaded the public Lite menu. Gameplay, sustained performance and a cold load under 60 seconds remain unconfirmed. Firefox remains untested.
- Blender 4.3.2 reimported Ion.fbx. Select Overlap selected zero UV loops. The mean absolute difference between geometric and UV triangle angles was 5.06 degrees and the maximum was 28.09 degrees. Inspect the largest deviations before claiming a distortion-free unwrap.
- The Windows capture run completed all three sectors in 183.68 simulated seconds and produced 2,884 frames. Use Station.CaptureBuild in Unity batch mode with the Windows target, then launch the resulting player with -flightTest -fullRoute -recordRoute in a visible window. The player writes JPEG frames to FlightTest next to the executable. Use a fresh writable build directory.
- Editor settings use Visible Meta Files and Force Text. The three gate clips still use code-generated easing. To author a replacement, select the Airlock in each sector and open Window > Animation > Animation. Edit the corresponding Gate0, Gate1 or Gate2 clip. Record the local Y position at the closed and open poses. Use the Curves view to soften the start and stop. Verify the clearance and collision timing during play. Preserve the Open clip binding and save the scene.

## Version 1.2

**Geometry.** Blender 4.3.2 imported the exported FBX with 168 vertices and 158 faces of positive area. Each planar face has its own UV island. Select Overlap selected zero loops. Across triangle corners, the mean absolute difference between UV and geometric angles dropped from 5.06° to 0.002° and the maximum fell from 28.09° to 0.021°. This measures angular distortion. It cannot rule out every visible texture seam.

**Airlocks.** Each gate keeps local Z at 25 throughout its descent. CheckStation samples the actual clip at 25 times, including both endpoints. It checks horizontal drift, monotonic travel, easing and final clearance. The editor shortcuts under Helio → Animation select the relevant object and clip. These checks do not establish student authorship in the Animation window.

**Windows.** Both simulated keyboard runs completed the three sectors and reached the escape pod. Full Mission took 183.68 seconds of simulated time. Quick Run took 78.70 seconds. Neither measures typical first-time play.

**WebGL.** The HUD reuses label styles and draws text and backgrounds only during repaint. Lite uses half resolution on each axis, a 28-unit far plane and one pixel light. The startup timer measures elapsed navigation time until Unity initialization resolves, including any browser delays.

A local diagnostic copy on an RTX 3060 Laptop GPU reached the Dock in both browsers. The initialization counter showed 2.7 s in Chrome Lite and 0.7 s in the in-app browser on Balanced. The F3 display showed 3 and 144 FPS respectively. These are individual readings with different presets, not controlled benchmarks. Chrome fell below target even in Lite. The local test cannot predict public download times.
