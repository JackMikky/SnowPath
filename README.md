# SnowPath

A Unity URP Shader Graph sample demonstrating interactive snow trails and surface deformation using a Render Texture.

## Requirements

- **Unity**: `2022.3.62f3` (URP `14.0.12`)

## How It Works

SnowPath records the player's movement into an off-screen Render Texture via a dedicated layer and orthographic camera, then reads that trail mask in Shader Graph to deform vertices and blend surface materials.

```text
Capsule (PlayerMove.cs)
  └─ Particle System (Layer: Path, stationary trail particles)
        │  [culled by Main Camera, rendered only by RenderCamera]
        ▼
RenderCamera (Orthographic, Top-Down, Culling Mask: Path)
        │  renders into
        ▼
PathRT.renderTexture (1024×1024)
        │  bound as _PathMap in Snow.mat
        ▼
Snow.shadergraph (on MeshGround)
  ├─ Vertex Displacement: 3×3 box-blurred _PathMap height subtracted from Position.y
  └─ Surface Blending: Lerp BaseColor, NormalTS, and Smoothness via _PathMap
```

### 1. Trail Capture (`Assets/Scenes/Snow.unity`)

- **Player & Particle Emitter**: `Capsule` moves via `PlayerMove.cs` (`W`/`A`/`S`/`D` in `FixedUpdate`). Its child `Particle System` sits on the **`Path` layer** (Layer `6`) and emits stationary particles (`Start Speed = 0`, `Start Lifetime = 25s`, `Rate over Distance = 10`, `Rate over Time = 1`) using `ParticalMaterial.mat`.
- **Layer Isolation & Top-Down Capture**: `Main Camera` excludes the `Path` layer from its Culling Mask so trail particles remain invisible in the main view. `RenderCamera` is an orthographic top-down camera (`Rotation = (90, 0, 0)`, `Orthographic Size ≈ 20.41`) whose Culling Mask renders **only** the `Path` layer onto a black background into `Assets/PathRT.renderTexture` (`1024×1024`).

### 2. Vertex Deformation & Surface Blending (`Assets/Shaders/Snow.shadergraph`)

`Snow.mat` applies `Snow.shadergraph` to `MeshGround.fbx` with `PathRT.renderTexture` bound to `_PathMap`:

- **Vertex Displacement (`Vertex Pos` group)**:
  - `CalculateHeightPos` (HLSL Custom Function) performs a 3×3 box filter over `_PathMap` (`SAMPLE_TEXTURE2D_LOD(..., 1).r`) using `Blur = PathEffectRadius / 100` as the UV offset step.
  - The averaged height (`saturate(mean_height / 9.0)`) is scaled by `HeightMultiplier = Height Multiplier / 100` and subtracted from object-space `Position.y` to carve a smooth depression into the ground mesh.
- **Surface Blending (`Color`, `Normal`, `Smoothness` groups)**:
  - `_PathMap` is clamped by `PathColorBlending` to produce the `Lerp` mask `T` across three PBR channels:
    - **Base Color**: blends `MainTexture` with `PathTexture * PathColor` (using `Tilling` for path UVs).
    - **Normal (Tangent Space)**: blends unpacked `MainNormal` and `PathNormal`.
    - **Smoothness**: inverts `MainSmoothTexture` and `PathSmoothTexture` (converting height/roughness maps to smoothness), scales by `MainSmooth` / `PathSmooth`, and blends between them.

## Project Structure

- `Assets/Shaders/Snow.shadergraph` — Snow shader built in Shader Graph (3×3 blurred `_PathMap` vertex displacement and PBR surface blending)
- `Assets/PathRT.renderTexture` — `1024×1024` Render Texture recording the trail path
- `Assets/Scenes/Snow.unity` — Main demo scene (`Capsule`, `Particle System`, `RenderCamera`, `MeshGround`, `Main Camera`)
- `Assets/Materials/` — `Snow.mat` (ground surface material) and `ParticalMaterial.mat` (trail particle material)
- `Assets/Scripts/PlayerMove.cs` — Simple `WASD` movement controller
- `Assets/Textures/` — Ground (`ground_0030_*`) and Ice (`ice_0001_*`) PBR texture sets

## Controls

- **Move**: `W` / `A` / `S` / `D`

## Texture Files

[Snow Path Texture files: Google Drive](https://drive.google.com/drive/folders/1dWDRmJ09bhqSjFjz8zo32wsUb5IDQVkA?usp=drive_link)
