# Free Low Poly Taiwan Sampler – Scooter, Traffic Light, Gacha, Milk Tea, Sky Lantern & Cat — FBX

Thanks for getting this pack! If it helps your project, a quick rating on Fab really helps a small solo shop.

FREE: 13 stylized low-poly models picked from the five Kobo Taiwan kits - a taste of each, and every one of them does something. Formats: GLB / FBX / Blend (one zip per format, see Downloads below). Godot 4 sample project included (GLB zip); usable in Unity / Unreal.
RIDE A SCOOTER: the Night Market scooter is rideable in the sample (throttle, brake, lights, indicators, horn).
A TRAFFIC LIGHT THAT REALLY WORKS: red, yellow, green, the countdown, the red man and the two frames of the walking green man are separate parts. The sample runs the cycle; press the button and the green man comes sooner.
PLAY: turn the gacha dial and a capsule rolls out (pop it open), sip a pearl milk tea through the straw, throw the moon blocks (real physics: yes / ask again / no), light a sky lantern and let it go, bow with incense, pet the sleeping cat, sit on a red stool.
NPCs use them too: a kid plays the gacha, a neighbour sips a milk tea on a stool and pets the cat, someone presses the button and crosses, and at night someone lets a sky lantern go.
Every name and sign is invented and in Traditional Chinese. No brand, chain or logo.
The full kits: Taiwan Night Market, Old Street, Temple, Shops and Street - same style, same palette, same scale, made to fit together.
Total 11864 triangles for one of each of the 13 models.
Good for: game jams, prototypes, Taiwan and East Asian town games, slice-of-life scenes.

- Units: meters, real-world scale.
- Materials: `palette32` (ONE 512x256 palette texture with 3-tone shading baked in; use nearest / point filtering), `Kobo_Emissive` (signals, light boxes, lamps; glows at night), `Kobo_Shadow` (optional soft contact shadow plane).
- Front = Blender -Y = glTF / Godot +Z. Transforms applied.
- FBX files embed the textures (also in palette/). Exported from Blender 5.1: 1 unit = 1 m, Y up.
- Names, signs and prices are invented, in Traditional Chinese. No real shop, chain, brand or logo is copied. The gacha capsule and the cup have no brand or character.
- The Godot sample has small original sound effects (gacha clack, capsule pop, crossing beep, moon blocks, shutter rattle) - free to use with the models.
- Made with AI assistance (CreatedWithAI). Checked in Godot 4.7.2. Unity: ready with the included import helper (see the Unity section). Unreal: standard FBX, not tested there.

## Downloads: one zip per format
This pack is delivered as 3 separate zip files. **This zip contains the FBX version only.** Download the other zips from the same store page if you need another format (you do not need all of them).

| Zip | Contains |
| --- | --- |
| `LowPolyTaiwanFreeSampler_GLB_v1.0.0.zip` | GLB models (glTF binary) + the ready-to-run Godot 4 sample project |
| `LowPolyTaiwanFreeSampler_FBX_v1.0.0.zip` | FBX models |
| `LowPolyTaiwanFreeSampler_Blend_v1.0.0.zip` | Blender (.blend) files |

The same README is in each model zip.

## How the pieces fit
- REAL SCALE: 1 unit = 1 m. Front = -Y (Blender) / +Z (Godot); origins on the ground.
- The townhouse is 4.66 m wide with a 2.5 m deep arcade (騎樓), its floor 0.15 m above the street: put several side by side to make a row.
- Traffic light: pole on the kerb of the lane it controls, arm over the lane, lamps toward oncoming traffic (rz = -90 for a lane heading +X).
- Hand-held things have a `grip` marker where the fingers close (the sky lantern has grip + grip_2 for two hands); the incense has a `Smoke_01` marker.
- The red stool has a `Sit_01` marker at seat height; the scooter has rider markers (seat_rider, grip_L/R, foot_L/R).

## Moving parts, things to try, collision
- 29 moving part(s) are SEPARATE child objects with their origin on the pivot: traffic light lamps, countdown, red man, walking green man (2 frames) and push button; the townhouse shutter and back door; gacha dials and chute flaps; the capsule top; mailbox slots; the cat's tail; the scooter's seat, side stand, lights and indicators. See PIVOTS.txt.
- Empties (markers): `Light_NN` = where a point light goes; `Sit_01` = seat; `grip` / `grip_2` = where a hand holds an item; `flame` = the sky lantern's burner (a light goes there); `Smoke_01` = the tip of the incense; scooter rider markers.
- Things to try in the Godot sample: E at the scooter rides it (W throttle, S brake, A D steer, E get off); E at the crossing button; E at the gacha dial, then pick up the capsule and E pops it; pick up the milk tea (E sips), the xiaolongbao (E eats), the incense (E bows), the moon blocks (E throws), the sky lantern (E lights it, E lets it go); E at the cat pets it; E at a stool sits; E or click opens the shutter and the mailbox slots; N = night / day; G = model gallery.
- `<name>_shadow` = a 2-triangle soft shadow plane under props. Delete it if you use real-time shadows only.
- FBX: simple collision is included as `UCX_<name>_NN` (Unreal picks it up on import): boxes for the townhouse walls and arcade pillars, the traffic light pole, the mailboxes, the gacha machine, the stool and the scooter. Hand-held things have no collision.

## LODs (lighter versions for far away)
- 5 heavier models come with LOD1 (and some with LOD2): about 46 % fewer triangles at LOD1, same palette, origin and size. Collision stays on the full model. Suggested switch: LOD1 below 25 % of screen height, LOD2 below 10 %. Full list: LODs/LOD_LIST.txt.
- Unity: LODs/Unity_LODGroup/<model>_LODs.fbx imports as a LOD Group (single-mesh models). Unreal: LODs/<model>_LOD1.fbx / _LOD2.fbx.

## Contents

### Street (from the Street kit)
- Arcade townhouse, 2 floors (shutter, back door) - Taiwan Street kit — `qilou_townhouse_d_01` (2672 tris, 2 moving part(s))
- Traffic light (red / yellow / green, countdown, walking green man, push button) - Taiwan Street kit — `qilou_traffic_light_01` (767 tris, 8 moving part(s))
- Mailboxes green + red (slots flap) - Taiwan Street kit — `qilou_mailboxes_01` (802 tris, 2 moving part(s))
- Gacha machine (2 dials, chute flaps) - Taiwan Street kit — `qilou_gacha_machine_01` (1520 tris, 4 moving part(s))
- Gacha capsule (top pops off) - Taiwan Street kit — `qilou_tool_capsule_01` (116 tris, 1 moving part(s))

### Ride and sit (from the Night Market kit)
- Scooter (rideable in the sample: lights, indicators, horn; seat lifts) - Taiwan Night Market kit — `yeshi_scooter_a_01` (2752 tris, 11 moving part(s))
- Red plastic stool (sit) - Taiwan Night Market kit — `yeshi_stool_red_01` (266 tris)

### Things to hold and use (Old Street, Temple, Shops kits)
- Xiaolongbao in a bamboo steamer - Taiwan Night Market kit — `yeshi_food_xiaolongbao_01` (1034 tris)
- Pearl milk tea (carry it, sip through the straw) - Taiwan Shops kit — `dian_tool_milk_tea_01` (176 tris)
- Sky lantern (light it, let it go - it rises) - Taiwan Old Street kit — `laojie_tool_sky_lantern_01` (1093 tris)
- Sleeping cat (tail flicks, pet it) - Taiwan Old Street kit — `laojie_cat_sleep_01` (238 tris, 1 moving part(s))
- Moon block (throw two: yes / ask again / no) - Taiwan Temple kit — `miao_tool_moon_block_01` (282 tris)
- Incense sticks (smoke marker; bow three times) - Taiwan Temple kit — `miao_tool_incense_01` (146 tris)

## Works with
Same palette and scale as the other Kobo Assets packs. A free taste of the Kobo Taiwan series: Night Market, Old Street, Temple, Shops and Street kits (same style, palette and scale).

## Credits
- Lettering on signs: Noto Sans TC (OFL 1.1), LXGW WenKai (OFL 1.1), AR PL KaitiM Big5 (Arphic Public License). Baked into the models as geometry; no font files are included.

## Version history
- 1.0.0: first release.

## License (for buyers)
A short summary of what you may do with this pack. The licence of the store you bought it from (on Fab: the Fab Standard License / EULA) is the binding one and wins if anything here differs.

You may:
- use the assets royalty-free in personal and commercial projects: games, apps, VR/AR, films and videos, renders, streams, prototypes and client work;
- edit, recolour, cut apart and combine them with other assets;
- distribute them as part of a finished game, app, video or render (inside that product, not as separate asset files for others to reuse).

You may not:
- resell, share, give away or re-upload the asset files themselves, original or modified: not on their own, not inside another asset pack, template, kit or library, and not in a public repository;
- present the assets as your own work for sale as assets.

Created with AI-assisted tools.
Credit ("Assets by Kobo Assets") is welcome but not required.

## Unity
Unity ready: the import helper is tested in Unity 6.6 (6000.6), URP and the Built-in render pipeline.
1. Copy the whole `LowPolyTaiwanFreeSampler/` folder into your project's `Assets/` folder (not just the FBX files). It brings `models/`, `palette/` and the import helper `Unity/Editor/KoboFbxPostprocessor.cs` along.
2. That's it. Unity compiles the small helper (Editor only, it is not part of your build) and sets every model up on import:
   - assigns the palette texture and turns off mipmaps and compression on it (keeps the flat colours crisp at any distance),
   - makes `Kobo_Emissive` glow (lamps, lanterns, candles, light boxes),
   - makes glass and blob shadows transparent (blob shadows cast no shadow),
   - turns every `UCX_` mesh into a convex Mesh Collider and hides it.
If the models were imported before the helper, right-click the pack folder > Reimport.
Own several Kobo packs? Copy them all: each pack's helper sits in its own Editor assembly (`.asmdef`), so the copies do not clash.
Without the helper the models still import at the right scale (1 unit = 1 m), but the texture is not assigned (assign the PNG from `palette/` to the materials by hand) and the `UCX_` boxes are visible (delete them or disable their renderers).
Moving parts are child objects with their pivots set; the play scripts are for the Godot sample only.


## Colour variants / カラバリ
`palette/variants/` contains alternative palette textures (same layout, zero extra polygons):
- `*_weathered.png` : old / abandoned look (faded, yellowed)
- `*_modern.png` : cool contemporary scheme
To use one, replace the palette texture in your material (or overwrite the original file with the variant, keeping its name).
