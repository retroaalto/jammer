# Plan: Colorful Multi-Tone Audio Spectrum Bar

## Goal

Replace the single-color ASCII bar visualizer (currently rendered entirely with one Spectre markup color) with a **multi-tone color gradient** that paints each bar based on its level — orange at low levels, yellow at mid, green at high — producing the rainbow-style bar shown in the reference screenshot. Existing single-color behavior stays as a fallback so existing themes keep working unchanged.

## Findings from the codebase

- **Rendering pipeline** is already isolated and easy to extend:
  - `Jammer.Core/src/Visual.cs:49` → `Visual.GetSongVisual(int length, bool isPlaying)` builds the bar character-by-character, then wraps the whole string with one `Themes.sColor(...)` call at `Visual.cs:137`/`:141` (one color for the entire output).
  - `Jammer.Core/src/Components/VisualizerComponent.cs:28` → `RenderDirect(...)` writes that string to the console via `AnsiConsole.MarkupLine`.
  - The animation loop is `Start.EqualizerLoop` (`Start.cs:326`) which ticks every `Visual.fileContent` ms (35 ms default, from the `Visualizer.ini` template).
- **Color theming** uses `Themes.sColor(str, color)` (`Themes.cs:322`) which produces Spectre markup like `[yellow]▇[/]`. Spectre can be nested, so wrapping each bar character with its own color tag is straightforward.
- **Theme model**: `VisualizerTheme` (`Themes.cs:526`) has `PlayingColor` (single string) and `PausedColor`. No per-bin colors yet.
- **No BASS changes are required**: `Bass.ChannelGetData(...)` already returns the FFT samples we need; we just stop folding the whole string into a single color and instead color each block based on its mapped level.

## Design

### Intensity buckets

Map each Unicode block's normalized intensity (`0..1`) to one of three colors:

| Level              | Default color | Theme key          |
| ------------------ | ------------- | ------------------ |
| Low (0.0 - 0.4)    | `orange1`     | `LowColor`         |
| Mid (0.4 - 0.7)    | `yellow`      | `MidColor`         |
| High (0.7 - 1.0)   | `green`       | `HighColor`        |

Rationale: thresholds match the reference screenshot (orange → yellow → green), the colors are Spectre.Console-native names so no new palette parsing is needed, and existing themes that only set `PlayingColor` keep working as a fallback.

### Paused gradient

For paused playback, mirror the gradient with dimmer equivalents so the paused bar still shows three tones but reads as "quiet".

| Level              | Default color | Theme key              |
| ------------------ | ------------- | ---------------------- |
| Low (0.0 - 0.4)    | `grey50`      | `PausedLowColor`       |
| Mid (0.4 - 0.7)    | `olive`       | `PausedMidColor`       |
| High (0.7 - 1.0)   | `darkgreen`   | `PausedHighColor`      |

### Backward compatibility

- If the new `*Low/Mid/High*Color` keys are missing from a user's theme JSON, fall back to `PlayingColor` (or `PausedColor`) for all buckets — i.e. preserve today's single-color look.
- `AddAllMissingPropertiesInJsonFileIfMissing` (`Themes.cs:226`) already injects missing keys for existing themes, so once we add the new properties to the default theme JSON and `VisualizerTheme`, every user theme gets the new keys on next launch.

## Code changes

### 1. `Jammer.Core/src/Themes.cs`

- Extend the `Visualizer` section in the default theme JSON (`Themes.cs:145`):

  ```jsonc
  "PlayingColor": "white",
  "LowColor":     "orange1",
  "MidColor":     "yellow",
  "HighColor":    "green",
  "PausedColor":  "yellow",
  "PausedLowColor":  "grey50",
  "PausedMidColor":  "olive",
  "PausedHighColor": "darkgreen"
  ```

- Add to `VisualizerTheme` (`Themes.cs:526`):

  ```csharp
  public string? LowColor { get; set; }
  public string? MidColor { get; set; }
  public string? HighColor { get; set; }
  public string? PausedLowColor { get; set; }
  public string? PausedMidColor { get; set; }
  public string? PausedHighColor { get; set; }
  ```

- Add a small helper `Themes.BucketColor(VisualizerTheme v, bool playing, float normalized)` returning the color name for the bucket, with the single-color fallback described above.

- `sColor` (`Themes.cs:322`) is reused unchanged — `[color]…[/]` markup is already Spectre-compatible when concatenated.

### 2. `Jammer.Core/src/Visual.cs`

- Refactor `GetSongVisual` (`Visual.cs:49`) to:
  1. Keep building per-bin Unicode characters into a list (not a single `StringBuilder`) so we can wrap each independently.
  2. Replace the final `Themes.sColor(str, ...)` (`Visual.cs:137`/`:141`) with a loop that picks `BucketColor(theme, isPlaying, level)` per bin and wraps that single character with `Themes.sColor(char, color)`.
  3. Track each bin's normalized level (`(float)index / (unicodeMap.Length - 1)` — already what `index` represents).

- For an all-empty buffer (`str == ""`), short-circuit to the existing empty string so we don't emit dangling `[color][/]` pairs.

### 3. `Jammer.Core/src/Components/VisualizerComponent.cs`

- No structural changes required; the direct-renderer path keeps working.
- Consider replacing `AnsiConsole.MarkupLine` with `AnsiConsole.Markup` (no trailing newline) plus an explicit cursor movement so the cursor doesn't drift down by one line each frame. Trivial improvement worth bundling with this change.

### 4. `Jammer.Core/src/Visualizer.ini` template (`Visual.cs:12`)

- Add a comment block describing the new three-tone look and note that the colors come from the active theme.

### 5. `Jammer.Core.Tests`

- Add a test under `Jammer.Core.Tests/` that:
  1. Sets a fixed `Themes.CurrentTheme.Visualizer` with deterministic colors.
  2. Calls a new pure helper `Visual.BuildSpectrumBins(int length, float[] fftMock)` returning `IReadOnlyList<(char ch, float level)>`.
  3. Asserts each bin maps to the expected bucket color via `Themes.BucketColor(...)`.
  This keeps the FFT-dependent path out of unit tests but locks the gradient logic in.

## Tradeoffs / open questions

1. **Per-position vs per-level coloring?** Reference suggests color is driven by intensity (tall bars are green, short are orange). Plan uses per-level (uniform across the row width). Per-position (rainbow across frequencies) is also possible.
2. **Smooth gradient vs 3 hard buckets?** Plan proposes 3 hard buckets (orange/yellow/green). A smoother approach interpolates by emitting compound Spectre colors — richer but heavier markup per bin.
3. **Keep single-color fallback?** Plan keeps `PlayingColor`/`PausedColor` as fallback so existing custom themes don't break.
4. **Paused gradient or single color?** Reference only shows the playing state. Plan uses a dimmer three-tone gradient for paused; can fall back to today's flat color if preferred.
5. **Update default theme JSON or leave as-is?** Plan updates the default theme to expose the new keys; that triggers `AddAllMissingPropertiesInJsonFileIfMissing` on user themes too.

## Verification plan

1. `dotnet build jammer.sln` (must remain 0 errors; warnings unchanged).
2. `dotnet test jammer.sln --no-build` (existing 46 tests pass + new bucket-color test passes).
3. Manual: `dotnet run --project Jammer.CLI` with `LD_LIBRARY_PATH=$PWD/libs/linux/x64`, play a song, confirm three-tone bar appears; pause → muted three-tone; toggle theme with only `PlayingColor` set → falls back to single-color behavior.
4. Re-run `python3 scripts/build.py -t linux-x64 -C` to ensure release AppImage still builds.

## File touch list

| File                                        | Change                                                        |
| ------------------------------------------- | ------------------------------------------------------------- |
| `Jammer.Core/src/Themes.cs`                 | New theme keys, `VisualizerTheme` fields, `BucketColor` helper |
| `Jammer.Core/src/Visual.cs`                 | Per-bin coloring in `GetSongVisual`, INI template comments    |
| `Jammer.Core/src/Components/VisualizerComponent.cs` | Optional cursor-drift fix                             |
| `Jammer.Core.Tests/VisualizerBucketTests.cs` | New test for bucket mapping                                  |
