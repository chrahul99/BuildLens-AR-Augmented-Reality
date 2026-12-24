# BuildLens for mobile browsers

This directory is the deployable Vercel project. All runtime assets are under **public/**. The root **vercel.json** sets the output directory, allows same-origin camera access and declares binary response types. The Unity WebGL player is already compiled. There are no native app, subscription, API key or build dependencies.

## Deploy

1. Keep vercel.json alongside public/. Import this directory as the root of a Vercel project. Select **Other** for the framework, leave the Build Command empty, and use **public** as the output directory. Alternatively run `npx vercel --prod` in this directory with your Vercel account.
2. Open your production HTTPS domain in a full browser. Check that visitors have access under your chosen Vercel deployment protection settings.
3. Select **Open on phone** to show or download the QR code for this domain. The QR is generated locally. It contains the site root and excludes query strings and fragments. Generate the final QR from the production domain you intend to keep. The localhost preview shows guidance instead of generating an unusable localhost code.

[Vercel static build settings](https://vercel.com/docs/builds/configure-a-build) · [Vercel configuration](https://vercel.com/docs/project-configuration/vercel-json)

## Try AR

Print **public/House-01.pdf** on matte A4 landscape paper at actual size with the whole sheet visible. The bottom-left scale bar spans about 45.45 mm. The page is the tracking target. Its corner patterns do not open the app.

Open your site URL directly or scan the downloaded QR with your phone. Use current Safari on iPhone or Chrome on Android. Tap **Launch AR**, allow the camera and frame the entire printed drawing in good light. Landscape orientation helps. Once the status reads **Tracked**, move around the sheet. Press the circular arrow to restore alignment after rotating or resizing the model. **Explore in 3D** needs no camera.

The app requires WebGL 2, WebAssembly and browser gzip decompression. Keep WebGL.wasm.bin and WebGL.data.bin intact. These are precompressed transfer assets that mobile.js unpacks and gives to Unity. Do not manually add Content-Encoding: gzip to these files. A page served over HTTP from a LAN address may load 3D but block the camera.

## Checks

The packaged player ran in desktop Chrome with mobile touch emulation and a simulated target video. Tests exercised permission denial, pinch, orbit, long press, walkthrough, detection, loss, angled reacquisition and camera release. The download and decoded content of the generated QR were verified with a local test origin. The configured fields were checked against the corresponding Vercel schema definitions. The [Vercel site](https://buildlens-webar.vercel.app/) is live. Physical phone cameras and sustained mobile performance still need a device check.

The browser processes camera frames locally. This version recognizes the supplied Courtyard House sheet. Changes to the drawing require a matching tracking target and model registration.

## Refresh the Unity build

After building from Unity, run `python3 refresh_player.py` at the repository root. It copies the new loader and framework, compresses Unity's data and Wasm for transfer, and updates the tracking assets and printable plan. It preserves the mobile interface in `public/`, including the QR tool and browser decompression code. The Unity editor exports an independent raw player to `WebGL/`. If you change the HTML template, JavaScript controls, third-party libraries or CSS there, merge those edits into the mobile files too. Keep the Unity build name and output settings unchanged.

Run the [browser checks](BuildLens/Authoring/README.md#run-verification) against the updated site before deploying. If the production URL changes, replace the repository QR image with one downloaded from the new site.
