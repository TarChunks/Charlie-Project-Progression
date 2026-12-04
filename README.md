Charlie Final Project README\
Written by: Charlie Burnham\
Game Name: Star Crash\
\
Part 1:\
\
Multiple objects in Star Crash have been given proper texturing and normal mapping to make the game more visually interesting and prevent the game from appearing flat. Game objects given both textures and normals include the walls, flooring and the body of the UFO. All textures were made using Adobe Substance 3D Painter. The textures applied to these game objects are colourless so that their tints could be manually adjusted and tweaked using Shader Graph. I chose to do this because I wanted the opportunity to see how these textures would look like in Unity's engine before choosing what colour they'd be. All textures and normals can be disabled while playing the game by pressing the T key.\
\
Pictured below: Materials with textures and normals applied to them (in the following order, walls, wall corners, floors, UFO body)\
\
Pictured below: Shader Graphs of each material (in the following order, walls/wall corners, floors, UFO body)\
\
Pictured below: C# coding fragment of the key input that toggles textures and normals on all game objects\
\
Pictured below: Star Crash with and without textures and normals\
\
Part 2:\
\
Particle Systems:\
Star Crash has had two particle systems added to it that serve different purposes. Every falling star now has a particle system that spawns yellow particles as it falls to give the stars more visual flair. When the players shield is destroyed by a star particles pour out into the air to visualise the shield shattering into pieces. Notably the particle system is deactivated as soon as the invulnerability period after the shield is destroyed ends, which makes it a useful visual indicator that the invulnerability period is over and any hit will now kill you.\
Pictured below: The particle texture used for both implemented particle systems\
\
Pictured below: The code for the shield that causes the particles to disappear when the invulnerability timer expires\
\
Decals:\
Star Crash has decals that are applied to the floor through code. A prefab of a decal projector containing a crater texture was made. Then the script for the star was changed so that a decal projector is spawned whenever a star hits the floor. This makes the ground look more interesting and dynamic.\
\
Pictured below: The texture used for the decal in Star Crash.\
\
Pictured below: The code that spawns decal projectors when stars hit the ground.\
\
Scrolling Texture:\
A vertically scrolling texture has been added to the shield the player can pick up. This extra animation makes the game a little more lively looking.\
\
Pictured below: The grey texture with a white line that scrolls around the shield\
\
Pictured below: The Shader Graph of the shield texture\
\
