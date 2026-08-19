# Visualizer Multi-Tone Color Gradient

## Summary

This feature replaces the single-color ASCII bar visualizer with a multi-tone color gradient that paints each bar based on its level, with peak-hold animation that creates a smooth color trail as bars decay.

## Changes Made

### Files Modified

- **Jammer.Core/src/Themes.cs**
  - Added `BarColors` and `PausedBarColors` arrays to `VisualizerTheme` class (9 colors, one per bar level)
  - Added `LowColor`, `MidColor`, `HighColor`, `PausedLowColor`, `PausedMidColor`, `PausedHighColor` for backward compatibility
  - Updated `BucketColor()` method to use bar index instead of normalized level
  - Updated default theme JSON with new color arrays

- **Jammer.Core/src/Visual.cs**
  - Added peak tracking with decay for color gradient animation
  - Changed FFT processing values to sane defaults:
    - `FrequencyMultiplier`: 900000000 → 20
    - `LogarithmicMultiplier`: 4 → 1.0
  - Added `PeakDecayRate` parameter for controlling gradient trail speed
  - Added `peakLevels` array for tracking peak bar indices
  - Updated `GetSongVisual()` to track peaks and use bar index for coloring

### Files Added

- **Jammer.Core.Tests/VisualizerBucketTests.cs** - Unit tests for bucket color mapping
- **docs/visualizer-spectrum-plan.md** - Original plan document
- **docs/VISUALIZER_CHANGES.md** - This summary document

## New Features

### Per-Bar-Level Colors (9 colors)

Playing state (grey → red → orange1 → yellow → lime → green → cyan → blue → magenta):

| Bar Index | Character | Color   |
|----------|-----------|---------|
| 0        | (space)   | grey    |
| 1        | ▁         | red     |
| 2        | ▂         | orange1 |
| 3        | ▃         | yellow  |
| 4        | ▄         | lime    |
| 5        | ▅         | green   |
| 6        | ▆         | cyan    |
| 7        | ▇         | blue    |
| 8        | █         | magenta |

Paused state (muted versions):
grey30, darkred, darkorange, gold, olivedrab, darkgreen, teal, steelblue, darkviolet

### Peak Hold Animation

- Bars hold their peak color when they start falling
- Peak decays at `PeakDecayRate` (default 0.95)
- Creates smooth rainbow trail effect
- Tunable via `PeakDecayRate` in Visualizer.ini

### Fixed FFT Parameters

| Parameter | Old Value    | New Value | Description                    |
|-----------|--------------|-----------|--------------------------------|
| FrequencyMultiplier | 900000000 | 20 | Gain applied before log compression |
| LogarithmicMultiplier | 4 | 1.0 | Power exponent (1.0 = linear) |
| PeakDecayRate | N/A | 0.95 | Peak decay speed (0.9=fast, 0.99=slow) |

## Backward Compatibility

- If `BarColors` is not set, falls back to 3-bucket coloring (Low/Mid/High)
- If only `PlayingColor` is set, falls back to single-color mode
- Existing theme JSON files will get new keys on next launch via `AddAllMissingPropertiesInJsonFileIfMissing`

## INI Settings

New entries in Visualizer.ini:

```ini
FrequencyMultiplier = 20          # was 900000000
LogarithmicMultiplier = 1.0      # was 4
PeakDecayRate = 0.95            # new - controls color trail length
```

## Theme JSON Structure

```jsonc
{
  "Visualizer": {
    "UnicodeMap": [" ", "▁", "▂", "▃", "▄", "▅", "▆", "▇", "█"],
    "PlayingColor": "white",
    "LowColor": "green",
    "MidColor": "yellow",
    "HighColor": "red",
    "PausedColor": "yellow",
    "PausedLowColor": "grey50",
    "PausedMidColor": "olive",
    "PausedHighColor": "darkgreen",
    "BarColors": ["grey", "red", "orange1", "yellow", "lime", "green", "cyan", "blue", "magenta"],
    "PausedBarColors": ["grey30", "darkred", "darkorange", "gold", "olivedrab", "darkgreen", "teal", "steelblue", "darkviolet"]
  }
}
```

## To Continue Work

1. Test the visualizer with different music types
2. Adjust `PeakDecayRate` if color trail is too long/short
3. Consider adding configurable color themes
4. The `PeakDecayRate` decay is currently linear - could be made exponential for better effect
