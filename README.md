# Warfront Observer

Warfront Observer is a grand-strategy sandbox and geopolitical world simulator. Watch nations develop, fight dynamic frontline wars, form alliances, or reshape the world in God Mode.

## Latest downloads — v1.1.0

Open the [latest GitHub Release](https://github.com/siddop422/warfront-observer/releases/latest) for the current downloads:

- **WarfrontObserver.html** — one-file browser build. Save and open it in a current desktop browser. The core simulation runs locally.
- **WarfrontObserver.exe** — self-contained portable Windows x64 application. Microsoft Edge WebView2 Runtime is required.
- **WarfrontObserver-Compact.7z** — maximum-compression archive containing the EXE and HTML.
- **WarfrontObserver-Windows.zip** — standard ZIP archive containing both files.

The compact 7z archive is the smallest package option. The standalone EXE is available separately.

## Game systems

- Real-time nation simulation, economies, armies and changing frontlines
- Wars, diplomacy, peace deals, alliances and puppet states
- Scenario and ruleset selection
- Rankings, war history and alliance ledgers
- God Mode world editing and intervention tools
- Custom nation AI rule scripts and personality presets
- Canvas-based world map and built-in sound effects

## Keyboard controls

- **Enter / Space** — start from the title screen
- **Space** — pause or resume the simulation
- **P** — open/pause the game pause state
- **M** — mute/unmute sound
- **G** — toggle God Mode
- **L** — open rankings
- **1–5** — change simulation speed
- **Esc** — close the active panel or pause/resume

## Source and builds

The updated project source is stored in the source-parts folder as eight Base64 chunks of an XZ-compressed archive. GitHub Actions verifies its checksum, restores the source, builds a single-file HTML page, publishes the Windows app, and creates both ZIP and maximum-compression 7z packages.

The HTML build does not require Google Fonts or a local server. Optional Gemini-backed features may need network access and a user-provided API key; no API key is included in releases.

Older releases remain available in the Releases history.
