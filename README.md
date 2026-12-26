# SnowPath

A Unity URP Shader Graph sample demonstrating interactive snow trails and surface deformation using a Render Texture.

## Requirements

- **Unity**: `2022.3.62f3` (URP `14.0.12`)

## Project Structure

- `Assets/Shaders/Snow.shadergraph` — Snow shader built in Shader Graph (uses `PathRT.renderTexture` for vertex displacement and blending between snow/ground and ice surfaces)
- `Assets/PathRT.renderTexture` — Render Texture recording the trail path
- `Assets/Scenes/Snow.unity` — Main demo scene
- `Assets/Materials/` — `Snow.mat` and `ParticalMaterial.mat`
- `Assets/Scripts/PlayerMove.cs` — Simple `WASD` movement controller
- `Assets/Textures/` — Ground (`ground_0030_*`) and Ice (`ice_0001_*`) PBR texture sets

## Controls

- **Move**: `W` / `A` / `S` / `D`

## Texture Files

[Snow Path Texture files: Google Drive](https://drive.google.com/drive/folders/1dWDRmJ09bhqSjFjz8zo32wsUb5IDQVkA?usp=drive_link)
