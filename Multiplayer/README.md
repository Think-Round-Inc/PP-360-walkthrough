# Public gallery presence

The exhibit joins one shared room when a visitor starts either tour. The browser sends the viewer’s position. Other visitors appear as copies of the existing Viewer prefab with the seven glow materials assigned in rotation by availability. The room holds up to 64 connections and reuses colors after all seven are in use. Painting audio, menus, and tour progress run locally.

## Local verification

1. Run `npm ci` and `npm start` from this directory using Node.js 22 or later.
2. Keep `Endpoint` empty on the **Gallery Presence** component of **----- VIEWER -----** in `ParadiseExhibit`.
3. Build and run the Unity WebGL build on localhost. Open it in two browser windows, start a tour in each, then move one visitor while watching the other window. Exit a tour and confirm its avatar disappears.

## itch.io

Run `npm ci` and `npm start` on a host that supports long-lived WebSocket connections. Use a single server instance for the shared room. The server keeps the current visitor list in memory, and accepts WebSockets on `/gallery`. `GET /health` is available for hosting checks. Set `HOST=0.0.0.0` and use the host’s assigned `PORT` when it proxies connections. Terminate TLS at the hosting service and forward WebSocket upgrades to the server.

Set the **Gallery Presence** endpoint to the public `wss://` URL ending in `/gallery`, rebuild WebGL, and upload the build to itch.io as usual. If restricting browser origins with `GALLERY_ORIGINS`, set it to the exact origin serving the embedded build. Multiple origins can be separated by commas. Without a reachable service, the exhibit remains playable and periodically retries joining.
