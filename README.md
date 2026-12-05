# Warfront Observer

Warfront Observer is a grand-strategy sandbox and geopolitical world simulator. Watch a living world evolve, or take control and reshape it.

## Downloads

Open the **Releases** page for the latest builds:

- **WarfrontObserver.html** — a single-file web build. Download it and open it in a current desktop browser. The core simulation runs locally.
- **WarfrontObserver.exe** — portable x64 Windows launcher with the game HTML embedded. It requires the Microsoft Edge WebView2 Runtime.
- **WarfrontObserver-Windows.zip** — contains both downloads.

## Features

- Real-time world simulation with nations, economies, armies and changing frontlines
- Wars, diplomacy, peace deals, alliances and puppet states
- Scenario and ruleset selection
- Nation panels, rankings, war history and alliance ledgers
- God Mode tools for map editing and direct world interventions
- Custom nation AI rule scripts and personality presets
- Canvas-based world map and built-in sound effects

## Controls

- **Enter / Space** — start from the title screen
- **Space** — pause or resume the simulation
- **P** — open/pause the game pause state
- **M** — mute/unmute sound
- **G** — toggle God Mode
- **L** — open rankings
- **1–5** — change simulation speed
- **Esc** — close the active panel or pause/resume

## Build notes

The original project is included in `warfront-observer.zip` (React + TypeScript + Vite). GitHub Actions builds the downloadable single-file HTML and Windows executable from that source.

The HTML build does not need Google Fonts or a web server. The Windows wrapper uses WebView2, so install the [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) if Windows reports that the runtime is missing.

Some optional AI integrations may need network access and a user-supplied API key. No API key is bundled in the release.
