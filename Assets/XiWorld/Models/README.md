# XiRo, Guardian of Light

Xi's approved XiRo (final design, Dec 30, 2026), the character for all XiRo games and game art.

- `XiRo.fbx`: imported by Unity as is. In its import settings, Rig > Animation Type can be set to
  Humanoid (bones: Pelvis, Torso, Neck, Head, UpperArm/Forearm/Hand, finger bones, Thigh/Shin/Foot/Toe,
  each with `_L` / `_R`).
- `XiRo.glb`: the same model in glTF (the source; Unity needs a glTF importer package to open it).
- 1.80 m tall, facing forward, meshes `XiRo` (body) and `Lantern` (in the right hand).

Made in code with Blender: `tools/xiro-character/` in the XiRo-Games repository.
Not placed in a scene yet: this version is first person and has no avatar body.
