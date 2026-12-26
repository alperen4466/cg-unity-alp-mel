# The Last of Run

International Balkan University · Computer Graphics · Winter 2026/27  
Project type — interactive 3D game  
Team — Alperen Günışık and Melik Terziqi (student IDs pending)

## Project proposal

An astronaut has seven minutes in Full Mission or five minutes in Quick Run to restore power to a stranded orbital station and reach its escape pod. The dock, foundry and reactor each hold three amber power cells. The player must cross moving laser beams, retrieve the cells and activate a cyan terminal. In Full Mission, the player tracks three moving signals with A and D at each terminal. Entering a relay sequence opens the next airlock. A shield absorbs four hits, and completing a relay restores one charge. The player has to decide when to wait for a safe crossing and when to risk a hit.

The game uses a raised perspective camera so the player can see the route ahead. Changing the field of view brings the astronaut and the next hazard into closer view. Color and shape distinguish the objectives from hazards. The astronaut carries a gold eagle emblem and the call sign “alp-mel”.

The planned Unity 6 implementation combines a UV-mapped Blender cell with a procedural ring mesh. A survey drone follows a cubic Bézier path. Custom shaders model highlights on the cell and animate the laser bands. A skeletal walk cycle, collision events, particle bursts and short sound effects communicate movement and damage.

The evaluation will include a timed playthrough, a browser performance check and a comparison of the scene with shadows and post-processing switched on and off. The target is at least 30 FPS in WebGL and a load time under one minute.

This draft was prepared with OpenAI Codex. The team must confirm the design, document individual contributions and disclose AI use.


