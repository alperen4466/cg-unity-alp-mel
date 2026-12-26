# The Last of Run • Orbital rescue

[Play The Last of Run](https://alperen4466.github.io/cg-unity-alp-mel/) · [Lite mode](https://alperen4466.github.io/cg-unity-alp-mel/?lite=1) · [HD mode](https://alperen4466.github.io/cg-unity-alp-mel/?hd=1)  
[Full Mission video on Google Drive](https://drive.google.com/file/d/1f3AvaGWfh8k0TapFpBLTFdXGZhl3YDsU/view) · [Presentation slides](Docs/The-Last-of-Run.pptx) · [Windows v1.0 release](https://github.com/alperen4466/cg-unity-alp-mel/releases/tag/v1.0)  
[Quick Run demo, original v1.0](https://github.com/alperen4466/cg-unity-alp-mel/releases/download/v1.0/The-Last-of-Run-Demo.mp4) · [Windows and WebGL v1.2](https://github.com/alperen4466/cg-unity-alp-mel/releases/tag/v1.2)  
**International Balkan University · Computer Graphics · Winter 2026/27**  
**Team** — Alperen Günışık and Melik Terziqi. Student IDs and individual contributions have not been supplied.

[Project proposal](Docs/Proposal.md) · [Test notes](Docs/Verification.md) · [Oral exam practice](Docs/Oral-exam.md)

## Mission

Choose **Full Mission** for a seven-minute rescue or **Quick Run** for the original five-minute challenge. A stranded astronaut must cross the dock, foundry and reactor before the escape pod can launch. Each sector contains three amber ion cells, moving laser beams and a cyan relay. Collect all three cells and press E near the relay. In Full Mission, steer the gold marker with A and D to keep it inside the moving cyan band. Each of the three signals needs 12 seconds on target. Progress pauses outside the band and survives closing the terminal. After tuning, enter the digits in order to lower the gate. Quick Run goes straight to the digits. Laser hits consume shield charges, with two seconds of protection after a hit. Each restored relay recovers one charge up to the maximum of four. Crossing the final cyan strip completes the rescue.

## Open and build

1. Use Unity 6 LTS **6000.0.85f2**, Built-in Render Pipeline, with Web Build Support. Open the folder containing Assets, Packages and ProjectSettings. Allow Package Manager to resolve the manifest. Enable the new Input System if prompted and restart. Check Active Input Handling in Player Settings.
2. Open Assets/Station/Helio.unity or select **Helio → 1 Create station**. The generated scene is editable. Keep its .meta files and commit the generated Station folder after verifying it. The generator opens an existing scene without rebuilding it.
3. Run **Helio → Validate station**, then **Helio → 2 Bake probes**. Inspect the lighting data and check the Reflection Probe in the Inspector. If necessary bake its snapshot manually. Select Helio → Animation and choose a gate to open its clip in the Animation window. Author your own eased keys. Validate station checks 25 poses on each gate before building. Check Visible Meta Files and Force Text.
4. Play the scene. Check all sectors, active physics, graphics settings and controls. Capture three distinct gameplay screens with F9 in the Editor. Add an animated GIF and link all captures here.
5. Switch to the Windows build profile, then choose **Helio → 3 Windows**. The ZIP goes into Build alongside Win12. For Web select the Web profile and choose **Helio → 4 WebGL**. Run python Source/webpage.py after a fresh build to install the quality selector. Serve Build/Web via HTTP. Test in a private desktop browser. Verify a load time below one minute and at least 30 FPS in Chrome, Edge and Firefox. These are acceptance targets.
## Controls

| Input | Action |
|---|---|
| Enter | Full Mission with signal tracking |
| Q | Quick Run without tracking |
| A and D at relay | Follow the moving cyan signal |
| WASD | Move relative to the deck |
| Left click | Cast a camera ray at a nearby cell |
| E | Scan the nearest cell or open a nearby relay |
| 1, 2, 3 | Enter the displayed relay sequence |
| C | Change the camera field of view |
| Esc | Close the relay or pause and resume |
| R | Restart |
| F3 | Display FPS and toggle shadows or post-processing |
| F9 | Save an Editor screenshot in Docs/Captures |

## Screenshots and verification

The 2 min 24 s v1.1 video shows a complete automated Full Mission run. The recorder samples 15 frames per simulated second and plays them at 20 frames per second. English captions explain the graphics techniques. The recording is silent and does not demonstrate sound, manual animation authoring or every editor setting. The v1.0 video covers the earlier short route.

The v1.1 Windows test completed Full Mission in 183.68 simulated seconds and Quick Run in 78.70. Human playtime remains unmeasured. The v1.1 public Lite build reached the Dock in Chrome but displayed 2 and 4 FPS on this test machine. Edge InPrivate reached the menu. See [verification details](Docs/Verification.md) for browser limitations.

## Course mapping

All object paths refer to the generated Helio scene. M denotes a mandatory item, B an optional item. The table describes source design. Authorship, manual editing, baking and runtime verification still need review.

| Requirement | Object and implementation | How it works |
|---|---|---|
| 3.1 M hierarchy | Explorer → Suit → Hip → Helmet, Editor/Systems.cs | A helmet offset stays local while the pilot turns in world space. |
| M scripted transforms | Sector → Surveyor, Mission.Update | Elapsed time advances displacement, spin and pulse scale. |
| M rotation | Explorer, Mission.FixedUpdate | LookRotation constructs the target rotation. Slerp interpolates orientations without an Euler angle decomposition whose axes can align and lose a degree of freedom. |
| M projection | Main Camera, Mission.Follow | C changes vertical FOV between 62 and 42 degrees. |
| M coordinate chain | Ion, Ceramic.shader | Model, view and projection are explained below. |
| B displacement | Beacon, Flux.shader | A sine wave offsets vertices along their normals. |
| B follow | Main Camera, Mission.Follow | Manual vector offset and exponential interpolation. No custom dot/cross basis claimed. |
| 3.2 M Blender | Cell → Ion, Source/Ion.blend | Scripted stepped capsule with 12-sided rings and FBX export. Student-authored replacement required. |
| M mesh | Cell → Beacon, OrbitMesh.Ring | 80 segments, 162 vertices, 160 triangles, UV seam and recalculated normals. |
| M curve | Surveyor, OrbitMesh.Point | Three interpolation stages implement a cubic Bézier curve. |
| B CSG, sculpt, voxels and LOD | Outside current scope | No credit claimed. |
| 3.3 M unwrap | Ion, Source/cell.py | Each flat face uses its own tangent and bitangent axes. Blender packed the islands with padding. The FBX overlap check selected zero UV loops. |
| M PBR | Tiles, Station.Materials | Albedo, tangent normal and metallic red channel with smoothness in alpha. |
| M tiling and scrolling | Tiles and Beam | Four by seven repeats per sector. Flux scrolls UV.y with shader time. |
| M procedural texture | Hull, Source/art.py | Code constructs seams, fasteners, vents and hazard stripes from pixel coordinates. Flux also computes bands per fragment. |
| M sky and filtering | Night, Orbit.png | The panoramic sky and maps use trilinear mip filtering to reduce shimmering as surfaces recede. |
| B render texture, decals and blending | Outside current scope | No credit claimed. |
| 3.4 M two shaders | Amber and Signal | Ceramic handles opaque lighting. Flux renders energy bands. |
| M lighting model | Ion, Ceramic.shader | A clamped normal–light dot product supplies Lambert diffuse. The light–view half-vector supplies a Blinn–Phong highlight. |
| M normals | Tiles, Relief.png | The deck shader reads the normal map in tangent space. |
| M transparency | Relay, Flux.shader | Source alpha controls additive blending with depth writes disabled. |
| B advanced shading | Beacon, Flux.shader | Vertex displacement only. No shading comparison or parallax mode. |
| 3.5 M lights | Directional, Point and Spot, Systems.cs | A directional key casts real-time shadows. Sector lights mark the deck and terminals. Verify bias on hardware. |
| M probes | Lighting grid and Reflection | Unity generated lighting data and reflection cubemaps. Re-bake after changing the scene. |
| M post | Optics, Systems.cs | Linear color, HDR grading, ACES, bloom and FXAA. Check the Web profile. |
| M picking | Main Camera, Mission.Scan | Physics.Raycast checks visibility before distance and collection. |
| M culling and FPS | Main Camera | Frustum and camera occlusion options enabled. Chrome Lite fell below 30 FPS. Baked occlusion data remains unverified. |
| B custom post, motion blur or SSAO | Outside current scope | No credit claimed. |
| B diagnostics | Flight director, Mission.OnGUI | F3 exposes frame rate and two effect toggles. |
| 3.6 M keyframes | Airlock, Station.Bay | Generated ease-in/out clip moves the gate down. The Animation window authoring step remains outstanding. |
| M skeletal animation | Explorer → Suit, Systems.Pilot | Five bones, skin weights and two looped clips mixed by the Speed parameter. |
| M simulation | Explorer, Shield.cs | Rigidbody gravity, capsule, deck colliders and OnTriggerStay handle hazards. |
| M particles | Ion spray, Mission | A short burst marks pickups and hits. |
| B IK, cloth, springs, crowds and ML | Outside current scope | No credit claimed. |
| 3.7 M controls | Flight director, Mission.Update | Keyboard and mouse use the Unity Input System. |
| M menus | Mission.OnGUI | Start, instructions, pause, failure, extraction and retry. |
| M sound | Flight director, Mission.Tone | Two synthesized, decaying non-musical signals identify success and damage. |

### From vertices to pixels

For a vertex of the cell, the model matrix places the mesh in world coordinates. The inverse camera transform maps that position into view space. Perspective projection maps it into clip space. The GPU divides by w and maps the result into the viewport. Ceramic uses UnityObjectToClipPos for this chain and keeps the normal, eye and lighting vectors in world space for consistent dot products.

## Team contributions

Alperen Günışık and Melik Terziqi are the named team members. Neither has a verified individual commit in this repository. The automated prototype and release work carry the Codex author name.

## Credits, contributions and AI disclosure

OpenAI Codex also implemented the UV revisions, gate controls and rendering changes in v1.2. It prepared the English slides, automated capture and captions. OpenAI Codex generated this prototype, including the C# scripts, shaders, Blender generator, textures, sound synthesis, documentation and tests. The team has yet to confirm individual contributions. The course requires student-authored mandatory features and an explanation of every line and shader node. Replace or independently implement the assessed work and record each member's actual contribution before submission. Codex also prepared the extended mission, test automation and oral practice material. The published history does not satisfy the required history of 20 meaningful student commits across several weeks.

- [Unity](https://unity.com/legal) and built-in primitives under the applicable Unity terms.
- [Input System 1.11.2](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/index.html), [Post Processing 3.4.0](https://docs.unity3d.com/Packages/com.unity.postprocessing@3.4/manual/index.html) and [uGUI](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/index.html). See the package LICENSE files for Unity's package terms.
- [Blender 4.3.2](https://www.blender.org/about/license/) is GPL software used to generate the capsule. Source/art.py uses [NumPy](https://numpy.org/doc/stable/license.html) and [Pillow](https://pillow.readthedocs.io/en/stable/about.html#license) offline. The textures and model are included.
- The optional standalone preview embeds [Three.js r160](https://github.com/mrdoob/three.js/tree/r160) under MIT with the license included. The Unity project has no Three.js dependency.




