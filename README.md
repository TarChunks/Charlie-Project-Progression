Charlie Final Project README\
Written by: Charlie Burnham\
Game Name: Star Crash\
\
Proposal:\
Star Crash is a game where you play as a UFO collecting coins while avoiding falling stars. The game features 1 hit kills meaning getting too close to the falling stars explosions means an immediate game over. The only way to save yourself from instant death is by collecting the shield power up that spawns in after a random duration, this shield allows the player to take on extra hit before dying, giving a long invincibility period after being hit. The player must collect 10 coins to win the game, if they take too long a large slow red star will spawn in and begin chasing the player, to encourage players to play faster.\
\
Part 1:\
\
Multiple objects in Star Crash have been given proper texturing and normal mapping to make the game more visually interesting and prevent the game from appearing flat. Game objects given both textures and normals include the walls, flooring and the body of the UFO. All textures were made using Adobe Substance 3D Painter. The textures applied to these game objects are colourless so that their tints could be manually adjusted and tweaked using Shader Graph. I chose to do this because I wanted the opportunity to see how these textures would look like in Unity's engine before choosing what colour they'd be. All textures and normals can be disabled while playing the game by pressing the T key.\
\
Pictured below: Materials with textures and normals applied to them (in the following order, walls, wall corners, floors, UFO body)\
<img width="448" height="864" alt="Screenshot 2026-12-04 113304" src="https://github.com/user-attachments/assets/dc92d47f-9077-492c-a29a-5ff99d1b7a3b" />
<img width="450" height="851" alt="Screenshot 2026-12-04 113319" src="https://github.com/user-attachments/assets/8833f1d0-659c-4a8c-88eb-23b877408f4f" />\
<img width="445" height="861" alt="Screenshot 2026-12-04 114138" src="https://github.com/user-attachments/assets/c38d2a4a-280f-462c-a2fc-d2fdd6de2a94" />
<img width="450" height="848" alt="Screenshot 2026-12-04 114153" src="https://github.com/user-attachments/assets/55874556-8634-4a8b-b53e-abdebb3bc5e1" />\
\
Pictured below: Shader Graphs of each material (in the following order, walls/wall corners, floors, UFO body)\
\
Pictured below: C# coding fragment of the key input that toggles textures and normals on all game objects\<img width="450" height="851" alt="Screenshot 2026-12-04 113319" src="https://github.com/user-attachments/assets/32857ddc-732a-474c-b19c-0a76f1b91a36" />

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
Reflection:\
I feel no need to beat around the bush, Star Crash is a game that was conceptualised, designed and created in a rush that sought to meet all of the criteria for the Computer Graphics projects with as little time spent and as little wiggle room that could lead to catastrophic time losses as possible. Because of this there really isn’t much in terms of dropped mechanics as my thought process was mostly dedicated towards thinking of the utilitarian basic needs of a project of this type rather than the kind of extra, out of the box ideas that would end up being scrapped. The only conceptualised feature that failed to make it to the final game was a particle system that would spray sparks whenever you bumped into the wall. As I had already implemented two different particle systems I figured that implementing a third wouldn’t do much to show off any unique skills I learned and it did not provide a practical gameplay element in the same way that the particle system attached to the invincibility frames of the shield did so it was ultimately dropped.\
