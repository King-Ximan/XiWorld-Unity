# XiWorld (Unity)

© 2026 King Ximan / Nikola Solutions LLC. Private.

XiWorld rebuilt in Unity, so one project can reach Windows PC, PC VR (Quest over Link), Meta Quest on
its own, and later Xbox and PlayStation. The C++ XiWorld (XiRo-VR repo) keeps shipping on PC until this
version catches up.

## What's in version 0.1.0

- The hologram matrix landing world, ported piece by piece from the C++ `BuildStreet()`: glowing core,
  ring of pillars, floating cubes, the fruit store, trees, cars, truck and fences, on the cyan grid floor
  under the blue-hour sky. Same look, as asked.
- First person on a flat screen (keyboard and mouse, or a gamepad) and in a VR headset over OpenXR.
- Your Muse name and avatar (`profile.txt`, same format as the C++ version); XiRo only when none is set.
- The clean screen: nothing shown while you play; the header only at start and in menus; descriptions
  only for the selected item.
- The Gamebar (Tab, View on a gamepad, Menu on the left VR controller): XiWorld, Quests, Theatre,
  XiRo: Lantern Over Victoria, XiRo: Redline, XiRo: Sentinel (full games inside XiWorld, not quests),
  Muse profile, Settings. The games, quests and theatre say "coming soon" for now.
- Settings: voice control (off by default, opt-in only), graphics Auto/High/Low, VR snap or smooth turn.
- Not in the PC version: the builder and the desktop. They belong to the Quest and VR versions only and
  come later from the private code.

Not yet: quests, the three games, the theatre with the extra-large browser wall, multiplayer rooms,
Muse avatar bodies, voice commands, typing a Muse name inside VR.

## Open it in Unity (Xi, one time)

1. Make a free Unity account at unity.com and install **Unity Hub**.
2. In Unity Hub, install **Unity 6.7 LTS** with the modules **Android Build Support** (with OpenJDK and
   Android SDK & NDK) for Quest. Windows build support comes with the editor on a Windows PC.
3. Unity Personal is free while Nikola Solutions has under $200K in revenue and funding over the last
   12 months. It covers PC and Quest. Xbox and PlayStation need Unity Pro later.
4. Get the project: in GitHub Desktop, clone `King-Ximan/XiWorld-Unity`, or download it as a ZIP.
5. Unity Hub > Add > Add project from disk > pick the folder > open it with Unity 6.7 LTS.
6. On first open, setup runs by itself (Console shows "XiWorld setup"): it adds URP, Input System,
   XR Plug-in Management and OpenXR, reloads once, makes the scene and turns on OpenXR for PC and Quest.
   If Unity asks to restart for the new input system, say Yes.
7. Open `Assets/Scenes/XiWorld.unity` and press **Play**.

If the Console says it couldn't turn on OpenXR: Edit > Project Settings > XR Plug-in Management, tick
**OpenXR** on the PC tab and the Android tab; on the Android tab under OpenXR, tick **Meta Quest** and add
**Oculus Touch Controller Profile**. Tools > XiWorld > Set up project runs setup again.

## Controls

| | Keyboard and mouse | Gamepad | VR controllers |
|---|---|---|---|
| Move | WASD | Left stick | Left stick |
| Look / turn | Mouse (click to capture) | Right stick | Head, right stick snaps 45° |
| Jump | Space | A | A |
| Gamebar | Tab | View | Menu (left) |
| Choose / back | Enter / Esc | A / B | A / B |
| Controls card | H | Y | |
| Muse profile | F2 | | |

## Build

- **Windows PC:** File > Build Profiles > Windows > Build.
- **Quest (on its own):** turn on Developer Mode on the Quest (free Meta developer account), connect it
  by USB, File > Build Profiles > Android > Switch platform > Build And Run.
- **PC VR over Link:** run the PC build (or Play in the editor) with the Quest connected through Link or
  Air Link and the Meta Quest Link app set as the OpenXR runtime.

GitHub Actions (`.github/workflows/build.yml`) builds by hand only. It needs your Unity account as repo
secrets you add yourself (UNITY_EMAIL, UNITY_PASSWORD, UNITY_LICENSE) and the project's
`ProjectSettings/ProjectVersion.txt`, which Unity writes the first time you open the project. Private repo
Actions are also waiting on GitHub billing.

## Layout

- `Assets/XiWorld/Runtime` - game code (C#): start-up, landing world, player, input, HUD and Gamebar,
  Muse profile, settings. `Runtime/URP` adds bloom and only compiles once URP is in.
- `Assets/XiWorld/Resources/Shaders` - the sky, floor grid, solid and hologram shaders, ported from the
  C++ `PixelShader.hlsl`.
- `Assets/XiWorld/Editor` - the one-time setup.

## Porting notes

- The C++ world is right-handed and Unity is left-handed: Z is flipped, and rotations about X and Y
  change sign. `LandingWorld.P()` and `LandingWorld.R()` do this, so numbers can be copied from C++.
- Unity's cylinder is 2 m tall and the C++ one is 1 m; `LandingWorld.Piece()` halves its height.
