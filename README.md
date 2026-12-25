# BuildLens AR (Augmented Reality)
### See Beyond the Blueprint.

An interactive study of Courtyard House 01, a furnished two-storey home with a double-height living space, deep balcony and pool. The browser player is built in Unity 6000.6.0f1 with URP 17.6.0, Input System 1.20.0 and MindAR 1.2.5. It recognizes one specific ground-floor drawing.

[Open BuildLens](https://buildlens-webar.vercel.app/) · [Print the plan](House-01.pdf) · [Phone QR code](BuildLens-QR.png) · [Deploy on Vercel](DEPLOY.md)

![Unity WebGL running in Chrome](Verification/house.png)

## Try it on your phone

Open the live app in Safari on iPhone or Chrome on Android. Choose **Explore in 3D** to inspect the house immediately. For **Launch AR**, print the linked floor plan and allow the browser to use the camera.

1. Choose **Explore in 3D** for the complete camera-free experience. Drag to orbit, wheel to zoom, or right-drag to pan. On touchscreens, drag with one finger, spread or pinch to zoom and drag with two fingers to pan. Double-tap to reset. Hold a surface to inspect it.
2. For AR, print [House-01.pdf](House-01.pdf) on matte A4 paper in landscape at actual size. Keep every border feature. The scale bar should measure 45.45 mm from 0 to 5 m. Place the sheet flat in diffuse light. A second screen displaying the entire drawing can also be used for a quick experiment.
3. Open the HTTPS site from a camera-equipped phone, choose **Launch AR**, allow camera access and aim at the full sheet. Start roughly parallel, then move to an oblique view after recognition. The status should change from Scanning to Tracked. Wait for the eight-stage build or use Floors → Skip.
4. Orbit physically around the paper. Drag, pan or pinch in AR for a deliberate offset from registration. The circular arrow restores the paper alignment. Moving the drawing out of sight should hide the building after a brief tolerance. Bring it back to reacquire. Switching to 3D or hiding the tab stops the stream. Relaunch AR when returning from the background.

## Local preview

On macOS, run **Preview.command** from this folder and visit [the local preview](http://127.0.0.1:8080/). If a preview is already running, use that address directly. The script uses Python 3. On other systems, open a terminal in this folder and run the following.

```sh
python3 -m http.server 8080 --bind 127.0.0.1 --directory public
```

Keep the terminal open. Control-C stops the server. Opening index.html as a local file bypasses the web server and can prevent the WebAssembly and target files from loading.

## Tools

| Control | How to use it |
| --- | --- |
| Floors | Isolate either level, remove the roof, slide the levels apart or choose a room. In 3D, Plan uses an orthographic camera and isolates the selected level. Front and Perspective adjust the camera. Use All to restore both levels. In AR, look down at the paper for the overhead view. |
| Construction | Open Floors or More. Play, pause, reverse, replay, skip or drag the assembly percentage. Stages cover the foundation, ground storey, openings, furnishings, stairs, upper storey, roof and site. The sequence is a reversible assembly illustration. |
| Materials | Tap geometry or choose a finish group. Apply a swatch or tint to that group across the house or inside a tagged room. Undo, redo and reset work on the current session. Save finishes stores one local profile. Load saved restores it in the same browser and origin. Empty selections display a message. |
| Section | Enable X, Y or Z individually or together. The visible volume is their intersection. Move or invert each plane, or reset all. Terracotta faces fill closed convex structural cuts once the planes settle. |
| Sunlight | Set local date and time, latitude, longitude east, UTC offset including daylight saving, and the clockwise angle of geographic north from model +Z. The example starts at 34° N, 118° W, UTC−8. Change the offset to match the intended date and location. Compare sunlight with the roof off, shadows on and lamps off. |
| Measure | Tap two visible surfaces to draw a dimension. A third tap begins another. Select a room for width, depth, area and clear height. Metres and feet also change area units. Taps measure the source mesh even when storeys are separated or the miniature is resized. |
| Walkthrough | Select a room and enter. Drag to look and move using WASD or the joystick. Approach the straight flight from the entry, centred between the rails, facing the rear garden. Reopen Walkthrough to jump rooms. Exit returns to the preceding AR or 3D mode. Entering restores the structure and clears section planes. |
| More | Control coverage by group, highlight or isolate components, or use wireframe and X-ray. Electrical and plumbing start hidden. Choose their group and increase opacity, use Isolate, or enable X-ray. |
| Settings | Toggle orthographic projection in 3D, inspect the frame counter, change adaptive resolution, reset the view or download the plan. |

## Repository layout

| Path | Contents |
| --- | --- |
| [BuildLens](BuildLens) | Unity project with the scene, scripts, shaders, template and test suites |
| [Authoring](BuildLens/Authoring) | Editable Blender scene, generation scripts, image target compiler and browser tests |
| [Courtyard.glb](Courtyard.glb) | Model with named architectural groups for interchange |
| [public](public) | Deployable mobile player, QR generator, matching target, PDF and third-party notices |
| [Verification](Verification/RESULTS.md) | Recorded test results, screenshots and known limitations |

Vercel can serve this repository directly with [vercel.json](vercel.json). Keep the root at the repository top level and the output directory set to `public`. See the [deployment and rebuild guide](DEPLOY.md).

## Unity and editable source

Open **BuildLens/** in Unity Hub with **6000.6.0f1** and Web Build Support installed. Allow Package Manager to resolve the checked-in manifest and lock file. Switch the active build profile to Web. Open **Assets/BuildLens/Scenes/Courtyard.unity**. The project already contains its generated scene, ScriptableObjects, materials and prefab.

- **Tools → BuildLens → Generate Complete Project** recreates Courtyard.unity, its mesh assets, the BuildingRoot prefab, palette, camera, lighting, measurement UI, render settings and build scene list. Save custom changes to separate files before regenerating. It reads the precomputed Blender mesh stream, so Blender is only needed to edit or replace the geometry.
- **Tools → BuildLens → Build WebGL** builds the scene into the sibling WebGL directory. The responsive interface and tracking provider run in the Web template. Editor Play Mode previews the house and mouse orbit. Use the browser build for the full interface, touch, camera and AR.
- Unity expects project Web templates under **Assets/WebGLTemplates/BuildLens**. The template owns the responsive HTML controls. C# owns the model, rendering and interaction state. uGUI renders measurement graphics. The .jslib plug-in transfers events and live video into the Unity player.
- See [Authoring and replacement models](BuildLens/Authoring/README.md) for the Blender pipeline, FBX and GLB import, target compilation and testing.

To regenerate and build in batch mode, close the editor for this project and run from this folder on macOS.

```sh
UNITY="/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity"
"$UNITY" -batchmode -nographics -projectPath "$PWD/BuildLens" -buildTarget WebGL -executeMethod BuildLens.Generate.Build -quit -logFile "$PWD/build.log"
```

## Mobile release checklist

- Test on a real iPhone in Safari and an Android phone in Chrome. Record device, OS, browser, viewport orientation, temperature, loading time and frame rate. Verify 3D works without granting a camera permission. Deny AR once, confirm fallback, then allow access through site settings.
- Use the actual A4 print. Compare entry, garage, pool and wall corners with the ground-only model. Try portrait, landscape, shallow and steep angles, partial occlusion, moving the paper, complete loss and re-entry. Look for jitter, lag, drifting edges or a rotated camera image. Use Reset alignment after gestures.
- Test two simultaneous cuts and the exploded view. Measure the same pair of corners at two model scales. Verify finish save and load after a reload. Walk upstairs and return to the tracked miniature. Repeat camera start and stop, rotate the phone mid-session and confirm the camera indicator clears on exit.
- Watch FPS in Settings for at least a minute in 3D, AR, X-ray and walkthrough. Investigate sustained readings below 30, memory-related reloads or increasing heat before publishing. Repeat on desktop Edge, Chrome and Safari.

## Scope and verification

This is a visualization of one authored house. Its 16 × 10 m footprint, 3.25 m storey interval, 6.88 m parapet and approximately 277 m² of gross slab area are model coordinates. The area includes the garage and excludes the balcony, upper living-room void and stair opening. Room numbers describe nominal rectangular plan zones. Actual clear floor area can differ with wall thickness and furnishings.

Daylight uses the [NOAA fractional-year equations](https://gml.noaa.gov/grad/solcalc/solareqns.PDF) with a directional light, approximate ambient response and emissive fixtures. There is no illuminance, code or construction validation. Services illustrate routes. Walking uses plan barriers, building bounds and a staircase ramp. Loose furniture has no physical collision. Section fill is limited to supported structural solids. Open geometry, complex concave imports, glass, furnishings and moving cuts may have unfilled edges.

The [verification record](Verification/RESULTS.md) covers Unity tests, desktop Chrome, desktop Safari and simulated target and touch inputs. Physical print tracking and sustained mobile performance still require device testing.

## Technology choices

[Upreal's configurator](https://uprealdigital.com/house-configurator-webar/) informed the choice of exterior, interior and plan views. All house geometry and the tracking sheet were authored for BuildLens. [Zappar's Unity self-hosting guide](https://docs.zap.works/universal-ar/unity/testing-and-publishing/self-hosting/) specifies an Enterprise plan and hostname registration. BuildLens uses [MindAR](https://github.com/hiukim/mind-ar-js) under its [MIT license](public/MindAR-LICENSE.txt). The tracker is bundled locally and requires no Zappar domain license or subscription. The separate [Unity browser bridge](https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-interactingwithbrowserscripting.html) passes poses to C#. Camera frames are processed in the browser. No account, camera upload, analytics service or native AR installation is part of this implementation.

