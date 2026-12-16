# MiSide Zero dcmp

Reconstructed Unity project of **MiSide Zero**, decompiled via custom [AssetRipper](https://github.com/AssetRipper/AssetRipper) from the latest available alpha build and manually repaired.

- **Unity:** 2021.3.45f2

---

## What was fixed

### Shaders
- `Aihasto/DrawWorld`, `Aihasto/DrawWorld Cutout`, `Aihasto/StandartCulling` — rewritten as Standard surface shaders (the export shipped unlit stubs, making the world look flat and overexposed)
- World outlines working
- `_PostProcess` post-processing disabled
- HELLOKIRI location lighting — raised ambient (sky/ground colors were near-black)

### UI / Menus
- Main menu buttons normalized: unified `button1` sprite, canonical `sizeDelta`/`localScale`, icon proportions fixed
- Settings rows (Audio / Graphics / Display / Controls) brought to a single width
- Text squashing inside buttons and widgets fixed
- **Critical click fix:** the fullscreen `Fade` overlay on FXCanvas (order=1) was intercepting every raycast — set `raycastTarget: 0` in all 4 scenes

### Editor tools (Assets/Editor)
- `ObjExporter` — **Tools → Export Selected/ALL to OBJ** (batch geometry export from .asset meshes)
- `FbxExporter` — **Tools → Export Selected/Scene Characters to FBX** (skeleton + weights, for characters inlined in scenes)

### Packages
- `com.unity.editorcoroutines` — required by Pinwheel MeshToFile
- `com.unity.formats.fbx` — official FBX exporter

---

## Known issues / not fully restored


menu,pause and subtires working.but cracking

### Texts
- Texts in scroll lists (language picker, resolution picker) exported with broken `localScale` — flattened into lines. A runtime fix (`UIButtonAspectFix.FixFlatTexts`) existed but was removed — **if a list renders flat, this is why**
- Some long texts may overflow button edges after width normalization

### Shaders / lighting
- `BasicMirror` (bathroom mirror) — stub, planar reflection does not work
- `OutlineFill`/`OutlineMask` — dead code, unused
- Some materials may have lost correct parameters (smoothness/metallic fallbacks)

### Assets
- Some scripts are decompiled stubs/simplified versions (ILSpy reference recovery loses part of the logic)
- Animations exported, but transitions/events may differ from the original
- Audio mixer groups may be simplified

---

## Structure

```
Assets/
  Kojo Stuff/Scenes/Vertical Slice/   — scenes (VSMenu, Version 1.9 POST, HELLOKIRI, Loading Screen)
  Mesh/                               — meshes (.asset)
  Texture2D/                          — textures
  Material/, Shader/, AnimationClip/  — materials, shaders, animations
  Scripts/Assembly-CSharp/            — decompiled game scripts
  Editor/                             — ObjExporter, FbxExporter, patches
Packages/                             — manifest.json + UIEffect (embedded)
ProjectSettings/                      — project settings
```

## Running

Open the folder as a Unity project in **Unity 2021.3.45f2**. Build scenes are in `EditorBuildSettings` — start from `VSMenu`.

chat: https://t.me/ytf_cmn_chat
