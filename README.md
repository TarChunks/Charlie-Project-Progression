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
Pictured below: All of the roughness textures and normal textures made for this final project (NOTE ADOBE SUBSTANCE 3D PAINTER WAS USED IN THE CREATION OF THESE TEXTURES)\
Order is as follows (Walls, wall corners, floors, UFO body)\
<img width="1024" height="1024" alt="Wall True Fixed_DefaultMaterial_Roughness" src="https://github.com/user-attachments/assets/81c3679f-71d2-4e9f-984d-022a8917e07a" />\
<img width="1024" height="1024" alt="Wall True Fixed_DefaultMaterial_Normal" src="https://github.com/user-attachments/assets/ffd79b7a-c817-4020-832a-6b3a4d01f07f" />\
<img width="1024" height="1024" alt="Wall Corner True Fixed_DefaultMaterial_Roughness" src="https://github.com/user-attachments/assets/21bcf688-9932-4b57-bc72-51f9c121c7fc" />\
<img width="1024" height="1024" alt="Wall Corner True Fixed_DefaultMaterial_Normal" src="https://github.com/user-attachments/assets/f3acb63d-44e1-4590-8d84-d3407595f3ba" />\
<img width="1024" height="1024" alt="floor better_Material_Roughness" src="https://github.com/user-attachments/assets/934155a0-b951-4f38-a03b-f283d5400c78" />\
<img width="1024" height="1024" alt="floor better_Material_Normal" src="https://github.com/user-attachments/assets/67556209-1d8f-47a9-9de1-a6c2c019119b" />\
<img width="1024" height="1024" alt="Player Character_Material Base_Roughness" src="https://github.com/user-attachments/assets/928f63a1-f9f9-4e27-ae0c-ffdc9d5286f3" />\
<img width="1024" height="1024" alt="Player Character_Material Base_Normal" src="https://github.com/user-attachments/assets/0c7b04da-18ad-4c08-a66a-3e2b083a8dcb" />\
\
Pictured below: Shader Graphs of each material (in the following order, walls/wall corners, floors, UFO body) note the toggles that are used to toggle the textures and normals on and off\
<img width="436" height="295" alt="Screenshot 2026-12-04 114658" src="https://github.com/user-attachments/assets/a9c972f5-faf4-407f-8b4a-18d1d56fbcc0" />\
<img width="569" height="351" alt="Screenshot 2026-12-04 114827" src="https://github.com/user-attachments/assets/950d4125-7732-4a35-801e-b01263f70714" />\
<img width="476" height="330" alt="Screenshot 2026-12-04 114838" src="https://github.com/user-attachments/assets/c1000e6b-c2f6-4b9c-a372-292052b9e237" />\
\
Pictured below: C# coding fragment of the key input that toggles textures and normals on all game objects\
<img width="750" height="253" alt="Screenshot 2026-12-04 115023" src="https://github.com/user-attachments/assets/293755fd-1e13-4318-b170-2b4ab830c5df" />\
<img width="798" height="403" alt="Screenshot 2026-12-04 115037" src="https://github.com/user-attachments/assets/c0fc56e3-2739-4b22-95b9-8901f8cfd2a0" />\
<img width="465" height="371" alt="Screenshot 2026-12-04 115058" src="https://github.com/user-attachments/assets/b0a00607-968f-4bcf-bad3-d4e989fd7f31" />\
\
Pictured below: Star Crash with and without textures and normals\
<img width="1089" height="613" alt="Screenshot 2026-12-04 115213" src="https://github.com/user-attachments/assets/742d9ef1-62ff-40c2-be80-f8ea93433427" />\
<img width="1091" height="610" alt="Screenshot 2026-12-04 115228" src="https://github.com/user-attachments/assets/2062957a-cbf1-4e8b-bc1c-8fc559533c0b" />\
\
Part 2:\
\
Particle Systems:\
Star Crash has had two particle systems added to it that serve different purposes. Every falling star now has a particle system that spawns yellow particles as it falls to give the stars more visual flair. When the players shield is destroyed by a star particles pour out into the air to visualise the shield shattering into pieces. Notably the particle system is deactivated as soon as the invulnerability period after the shield is destroyed ends, which makes it a useful visual indicator that the invulnerability period is over and any hit will now kill you.\
\
Pictured below: The particle texture used for both implemented particle systems\
<img width="1024" height="1024" alt="Spark Texture" src="https://github.com/user-attachments/assets/a33482da-bd30-4457-a8e2-7ab7fb047f95" />\
\
Pictured below: The code for the shield that causes the particles to disappear when the invulnerability timer expires\
<img width="1091" height="610" alt="Screenshot 2026-12-04 115228" src="https://github.com/user-attachments/assets/149914c6-214f-4bc0-b8ae-21f32591a6c7" />\
<img width="805" height="244" alt="Screenshot 2026-12-04 120015" src="https://github.com/user-attachments/assets/23666550-ec7b-4f55-ad90-5868babe091d" />\
<img width="464" height="77" alt="Screenshot 2026-12-04 115944" src="https://github.com/user-attachments/assets/8f97e1ff-8a6f-4f2f-bf99-61becbe4f126" />\
<img width="1012" height="117" alt="Screenshot 2026-12-04 115958" src="https://github.com/user-attachments/assets/f7ac4477-42bc-4e00-8223-99d1621037a0" />\
\
Decals:\
Star Crash has decals that are applied to the floor through code. A prefab of a decal projector containing a crater texture was made. Then the script for the star was changed so that a decal projector is spawned whenever a star hits the floor. This makes the ground look more interesting and dynamic.\
\
Pictured below: The texture used for the decal in Star Crash. Below that is the prefab that was created with a projector to project that decal onto surfaces with.\
<img width="1024" height="1024" alt="Decal Texture Transparent" src="https://github.com/user-attachments/assets/f9dee38d-a78a-475f-b8dc-551de0782c43" />\
<img width="545" height="283" alt="Screenshot 2026-12-04 140641" src="https://github.com/user-attachments/assets/96259420-2675-4de5-b0bc-6cb043e11f96" />\
\
Pictured below: The code that spawns decal projectors when stars hit the ground.\
<img width="296" height="24" alt="Screenshot 2026-12-04 120203" src="https://github.com/user-attachments/assets/d1505218-8778-4c86-83ce-0118e48da0bd" />\
<img width="1070" height="158" alt="Screenshot 2026-12-04 120212" src="https://github.com/user-attachments/assets/c7a869ab-cdf4-45a5-beba-95bc285d7bc3" />\
\
Scrolling Texture:\
A vertically scrolling texture has been added to the shield the player can pick up. This extra animation makes the game a little more lively looking.\
\
Pictured below: The grey shield texture with a white line that scrolls that indicates the rotation\
<img width="1024" height="1024" alt="Shield Texture Final" src="https://github.com/user-attachments/assets/20c910f3-e710-4290-8cbc-c664ffde33bd" />\
\
Pictured below: The Shader Graph of the shield texture\
<img width="449" height="301" alt="Screenshot 2026-12-04 120428" src="https://github.com/user-attachments/assets/5b903597-2c82-4d4c-b6f4-71e9943900eb" />\
\
Reflection:\
I feel no need to beat around the bush, Star Crash is a game that was conceptualised, designed and created in a rush that sought to meet all of the criteria for the Computer Graphics projects with as little time spent and as little wiggle room that could lead to catastrophic time losses as possible. Because of this there really isn’t much in terms of dropped mechanics as my thought process was mostly dedicated towards thinking of the utilitarian basic needs of a project of this type rather than the kind of extra, out of the box ideas that would end up being scrapped. The only conceptualised feature that failed to make it to the final game was a particle system that would spray sparks whenever you bumped into the wall. As I had already implemented two different particle systems I figured that implementing a third wouldn’t do much to show off any unique skills I learned and it did not provide a practical gameplay element in the same way that the particle system attached to the invincibility frames of the shield did so it was ultimately dropped.\
\
Links:\
https://youtu.be/_1v_jv5og_g
