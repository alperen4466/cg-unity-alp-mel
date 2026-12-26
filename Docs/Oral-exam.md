# The Last of Run • Oral exam practice

**Alperen Günışık and Melik Terziqi**  
Computer Graphics, winter semester 2026/27

Use these questions to rehearse the five-minute Q&A. Each team member should demonstrate an individual contribution and explain how it works without reading the script.

## 1. Transformations

**Why does the visor turn when the player turns?**  
The visor is a child of the hip under the suit. The world matrix multiplies the parent transforms by the visor's local transform. Its local offset can stay fixed while its world position changes. In the Inspector, compare the visor's local position with its world position during a turn.

**Why use quaternions?**  
LookRotation builds a target orientation from the movement direction. Slerp blends between the current and target orientations without interpolating three independent Euler angles. That avoids the loss of an independent rotation axis that occurs when Euler axes align. The movement check prevents a zero-length direction.

**What changes when C is pressed?**  
The camera's vertical field of view moves between 62 and 42 degrees. A narrower field of view makes the explorer appear larger without moving the camera closer. The model matrix places a vertex in the world, the view matrix puts it in camera space and the projection matrix maps it into clip space.

## 2. Modeling

**Why does an 80-segment ring need 162 vertices?**  
Each cross section has an inner and an outer vertex. The first pair is duplicated at the seam so the final texture coordinates can differ from the initial pair. Eighty quads use 160 triangles and 480 triangle indices. Open OrbitMesh.Ring and identify the first two triangles.

**How does the drone follow a curve?**  
OrbitMesh.Point linearly interpolates adjacent control points, interpolates the resulting points again and then interpolates the last pair. That is de Casteljau's algorithm for a cubic Bézier. Repeating the first control point at the end closes the path. It does not guarantee constant speed or a continuous tangent at the seam.

## 3. Texture mapping

**What does each deck texture store?**  
Hull supplies base color, Relief supplies tangent-space normals and Alloy supplies metallic values in red and smoothness in alpha. Scalar material values are linear data. The deck repeats the texture four by seven times. Mipmaps reduce detail at a distance and trilinear filtering blends neighboring mip levels.

**How can the laser move without rebuilding the mesh?**  
Flux subtracts a time-dependent offset from the vertical UV coordinate. The fragment shader evaluates a periodic function at that offset, so the visible bands move over the surface.

## 4. Shading

**Why does a highlight move when the viewer moves?**  
The diffuse component depends on the normal and light direction. The Blinn–Phong specular component also uses the normalized sum of the light and view directions. A higher exponent narrows the highlight. Ceramic uses 42. The rim term depends on the viewing angle.

**How do the two shaders differ?**  
Ceramic produces an opaque lit surface. Flux adds color weighted by source alpha without writing depth. Overlapping energy layers become brighter. The ripple parameter also displaces vertices along their normals.

## 5. Rendering

**Why keep several kinds of light?**  
A directional light casts the main shadows. A point light illuminates each sector and a spotlight marks the relay. Light probes store indirect lighting samples. A reflection probe captures the surroundings for specular reflections.

**How do you measure frame rate?**  
Count completed Update calls over a measured wall-clock interval. Dividing one by a capped simulation delta can hide long stalls. Compare the same view, resolution and hardware. A blank WebGL control can reveal browser scheduling problems. An in-app browser result alone cannot establish performance in Chrome, Firefox and Edge.

## 6. Animation and simulation

**What moves the bones?**  
Animator blends the idle and walk clips using Speed. Bind poses relate mesh vertices to the rest pose. Each rigid suit segment has a full weight on one bone. An organic character would typically use several weighted bones near a joint.

**Why doesn't the laser remove all four shield charges at once?**  
OnTriggerStay can fire on successive physics steps. After a hit, the mission ignores further damage for two seconds. Repeated contacts during this interval do not consume charges.

## 7. Interaction

**Why check both a ray and a distance?**  
The camera ray determines what the player can pick. The distance test prevents collection from across the room. Disabling a collected cell and recording its index prevent duplicate pickups.

**What is different in Full Mission?**  
Each relay presents three moving signals. A and D move the marker. Progress increases only inside the allowed band. Twelve seconds of tracking per cell means 108 seconds of active tracking across nine cells. The signal changes from a sine wave to a triangular sweep and then a combination of two frequencies. Quick Run skips this stage.

## Evidence to bring

Open the actual game, the Blender model, a shader, the scene hierarchy and the Git history. For each assessed feature, explain what you personally wrote, what was AI-assisted and what remains unverified. A generated clip is not evidence of editing keyframes in the Animation window.
