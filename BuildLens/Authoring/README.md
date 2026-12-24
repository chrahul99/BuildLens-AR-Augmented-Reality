# BuildLens authoring guide

The generated house is already in the Unity scene. Use these steps to change it. Keep a versioned copy of the project before regenerating because generated assets are updated in place.

## Geometry and tracking coordinates

Blender uses X east, Y north, Z up. The Unity space has X east, Y up, Z north. The ground finished floor is Y = 0. The house extends from (−8, −5) to (8, 5) in plan. One model unit is one metre. Each exported mesh has the same building origin. Positions are baked before export. MeasurementManager takes picked positions back to this space, independent of AR pose, user scale and exploded presentation.

The A4 drawing at 1:110 spans 32.67 × 23.10 model metres, centred at (0, −1) in plan. The MindAR input is the complete 1188 × 840 page. PaperTracker transmits the 16 column-major values of the GL camera pose, the target pixel dimensions and the vertical field of view after centre cropping. ARTrackingManager converts the handedness, reorders the basis for a horizontal building and moves from the marker's lower left to the ground origin. The one-metre +Z correction is in ARTrackingManager.Receive. Update it if the drawing centre changes.

The browser controller filters incoming poses, waits through short misses and continues matching on loss. Loss hides the root. CameraFeed uploads the same source video into a background texture through the .jslib plug-in. The shader applies the same cover crop. Camera intrinsics are estimated by MindAR. Test registration on each intended device. To change providers, implement the start/stop contract in tracker.js, publish the same calibrated matrix payload or replace IImagePose, and keep the tracking, user and content transforms separate.

## Regenerate the source house

Use Blender 5.1.2 or a compatible version and a Python environment with NumPy, Pillow, ReportLab and pypdfium2. The image compiler uses Node.js, Playwright and installed Chrome. The exact MindAR distribution is already in the Unity template. Run from BuildLens/Authoring. Adjust BLENDER for other platforms.

```sh
BLENDER=/Applications/Blender.app/Contents/MacOS/Blender
python3 -m venv .venv
. .venv/bin/activate
python -m pip install numpy Pillow reportlab pypdfium2
python layout.py
python textures.py
python print_plan.py
"$BLENDER" -b --factory-startup --python-exit-code 1 --python house.py
"$BLENDER" -b Courtyard.blend --python-exit-code 1 --python render.py
"$BLENDER" -b Courtyard.blend --python-exit-code 1 --python export_model.py
npm install --no-save playwright@1.62.0
node train.cjs ../Assets/WebGLTemplates/BuildLens
```

- **layout.py** holds nominal rooms, spawns, wall segments, opening positions, walking barriers and floor area. **print_plan.py** uses the same rooms and openings to draw a vector PDF and rasterizes that PDF for training. Furnishings, registration marks and site graphics are separately drawn symbols.
- **house.py** creates the Blender collections, furniture, stairs, glass panels, services, exterior and grounds. It writes Courtyard.blend and Courtyard.bytes. The stream contains a header for each surface group followed by triangle vertices in little-endian XYZ floats. The editor generates indexed Unity asset files and a barycentric UV channel for wireframe mode.
- **textures.py** makes deterministic surface maps and swatch previews. **render.py** renders the hero image with Cycles. **export_model.py** produces a GLB with named hierarchy parents. Append `-- . --fbx` to the Blender export command for both formats.
- **train.cjs** compiles the actual PNG with the distributed MindAR Compiler. Run it after every change to the marker image. Copy the new PDF to the distribution folder after rebuilding the Web player. Keep the PDF, PNG and .mind versions together.
- Run **Tools → BuildLens → Generate Complete Project**, then **Tools → BuildLens → Build WebGL**. Update any previously distributed archives. For a model edited directly in Blender, use export_model.py followed by the replacement pipeline below. Re-running house.py regenerates Courtyard.blend from code.

## Use your own GLB or FBX

This is an offline conversion for static models. No browser upload or reconstruction is required. Use the supplied Courtyard.glb as a reference. Apply the appropriate unit scale in the source DCC and check the axes after Blender import.

1. Group every mesh beneath one of the exact category names below. Add GroundFloor or FirstFloor above level-specific groups. Add an optional Room_0, Room_1 and so on below a category. Room numbers are zero-based indices in Plan.json. A valid example hierarchy is BuildingRoot → GroundFloor → ExteriorWalls → Room_1 → South pier.
2. The following category names are case-sensitive. Use Foundation, ExteriorWalls, InteriorWalls, Flooring, Doors, Windows, Furniture, Ceiling, Roof, Staircase, Electrical, Plumbing, Landscaping, SwimmingPool and ExteriorLighting.
3. Rename source materials to supported palette names. Concrete, Cement, Metal, Oak, Walnut, Marble, Tile, Brick, Glass, Linen, Clay, Sage, Ink, Leaf, Pine, Lime, Water, Light, Blue, Wire and Stone are recognized. The converter maps names to optimized BuildLens finishes. External texture graphs, skinning and animation are discarded. Missing groups or unrecognized material names produce an error.
4. Run one of these commands from this folder.

```sh
"$BLENDER" -b --factory-startup --python-exit-code 1 --python import_model.py -- /absolute/path/House.glb
"$BLENDER" -b --factory-startup --python-exit-code 1 --python import_model.py -- /absolute/path/House.fbx
```

5. Regenerate with the Unity menu. When present, Assets/BuildLens/Models/Replacement.bytes takes precedence over Courtyard.bytes. Move the replacement outside Assets and regenerate to restore the original. The converter combines triangles by category, level, room and palette entry. Validate scale and surface orientation before publishing.
6. For a different footprint, update layout.py, print_plan.py, the house-specific slot mapping in Surface.cs, the fixed stair run and boundary checks in WalkthroughManager.cs, the storey interval, camera framing and target offset. Regenerate Plan.json, drawing, target and launch image for that model. Change the storage key in ConfigurationManager.cs if material indices change. This keeps model dimensions, walkable space, room metadata and printed registration in sync. Importing geometry alone cannot infer those semantics.

## Run verification

Unity's Test Runner discovers Edit Mode and Play Mode suites under Assets/BuildLens/Tests. The tests assert properties of the original layout. Adapt the expected dimensions and scene name when replacing the design.

For browser tests, use the Playwright installation above, keep desktop Chrome installed and run the following commands from this folder. Each test serves the chosen build on a temporary loopback port and writes screenshots to work/. Use BUILD_LENS_TESTS to override the capture directory.

```sh
node Checks/testQA.cjs ../../public
node Checks/tiltQA.cjs ../../public
node Checks/phone.cjs ../../public
```

The target test substitutes a deterministic canvas video stream for camera hardware. It loads the production tracker, renders the printed page, removes it and restores a shifted, rotated perspective projection. Only the test harness provides this stream. The deployed player requests the real camera. The touch test uses Chrome emulation and deliberately denies permission.

