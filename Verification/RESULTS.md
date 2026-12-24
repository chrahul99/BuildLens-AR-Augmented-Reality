# BuildLens verification record

The project passed all ten Unity tests again after a fresh asset import without its generated Library cache. The release was built with Unity 6000.6.0f1 for WebGL 2 on macOS. All browser captures in this folder come from the running player. The launch illustration in the website is a separate Cycles render of the same Blender model.

## Recorded results

| Check | Observed result | Evidence |
| --- | --- | --- |
| Blender generation | 37,954 triangles in 224 surface groups, metric coordinates | Courtyard.blend and Courtyard.bytes |
| Interchange | Generated GLB and FBX files were each read back by the replacement converter in a temporary project copy. Each exported 201 combined groups. The checked FBX round trip retained 37,954 triangles and the original bounds within 0.01 mm. | [GLB](../Courtyard.glb) and the import/export scripts |
| Unity batch | Scene and prefab generated. Final WebGL build succeeded with no C# or shader errors in its log. | [Built player](../public/index.html), served via HTTP |
| Edit Mode | 7 passed, 0 failed. Hierarchy, dimensions, units, stairs, sun, clipping, pose conversion and staging. | [Test XML](EditMode.xml) |
| Play Mode | 3 passed, 0 failed. Scene commands, finish undo and redo, floors, assembly, walkthrough, caps and scale-independent dimensions. | [Test XML](PlayMode.xml) |
| Desktop Chrome | Launched the player. Exercised [ground isolation](ground.png), plan view, [two-point measurement](measure.png), imperial conversion, [explosion](explode.png), [multi-plane cuts](multi.png), inversion, [finishes](paint.png), history, [storage after reload](restored.png), X-ray, wireframe, timeline, day/night, room entry, WASD and resize. The harness checked numeric measurement output and the timeline at 65% and after reverse. | [Desktop log](Chrome-desktop.log) |
| MindAR in Chrome | Trained the full 1188 × 840 sheet. The compiler reported 30 and 26 tracking points across the two scales. A synthetic 960 × 720 video used the actual drawing. The app detected it, started assembly, hid the model on removal and reacquired a shifted, rotated perspective drawing with 34° simulated tilt. The camera track ended on return to 3D. | [Reacquisition](oblique.png), [loss](tracking-loss.png), [target log](Chrome-target.log) |
| Touch emulation in Chrome | 390 × 844 CSS pixels with touch events. Permission denial returned to 3D. Exercised drag, two-point pinch and pan, double-tap, long press, the joystick, room exit and lighting controls. | [Inspection](inspect.png), [bottom sheet](mobileFloors.png), [touch log](Chrome-touch.log) |
| Desktop Safari | Opened the loopback preview, launched 3D, verified the rendered furnished ground-only view and restored all levels. This was a visual smoke test. | Manual observation |
| Local hosting | HTTP 200 for index, Wasm and tracking data. Observed text/html, application/wasm and application/octet-stream respectively. | Preview.command |

## Performance observations

The counter records Unity LateUpdate frames per elapsed two-second window, rounded to whole frames per second. It measures player refresh. It does not measure image-tracker update frequency. In the included headless desktop Chrome runs the initial window reported zero during startup. Subsequent windows reported 59–60 FPS for desktop 3D, 59–60 for touch emulation and 57 and 60 for the short synthetic-target test. These are short local measurements under a 60 FPS cap. They cannot establish a sustained phone frame rate or a thermal budget.

Shared finishes, precombined geometry, culling groups, small procedural maps, a mobile shadow setting, one main directional light, opaque coverage dithering and adaptive resolution reduce work. The uncompressed Wasm binary is 33,580,985 bytes. The mobile build transfers it as a 9.3 MB gzip payload. Test cold-start time on the intended network.

## Remaining validation

The original local tests predated the [Vercel deployment](https://buildlens-webar.vercel.app/). Physical phones, a real printed target viewed through a camera, desktop Edge and a production Caddy instance remain untested. In particular, camera permission timing, autofocus, printed scale tolerance, drift at oblique angles, actual mobile memory and sustained mobile FPS need a device pass. The desktop Safari check covered 3D only. The template's storage configuration was subsequently updated and rechecked in Chrome. Automated screenshots supplement assertions. They do not certify every combination of controls or the visual accuracy of daylight.

Follow [the device checklist](../README.md#mobile-release-checklist) before shipping to clients.

