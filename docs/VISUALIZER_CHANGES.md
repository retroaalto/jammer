# Visualizer Multi-Tone Color Gradient

## Summary

This feature replaces the single-color ASCII bar visualizer with simple level-based coloring and two-row, 16-level bar rendering.

## Changes Made

### Files Modified

- **Jammer.Core/src/Themes.cs**
  - Added `BarColors` and `PausedBarColors` arrays to `VisualizerTheme` class
  - Added `LowColor`, `MidColor`, `HighColor`, `PausedLowColor`, `PausedMidColor`, `PausedHighColor` for backward compatibility
  - Updated `BucketColor()` method to use bar index instead of normalized level
  - Updated default theme JSON with new color arrays

- **Jammer.Core/src/Visual.cs**
   - Colors bars from their current height
   - Renders 16 bar heights across two terminal rows using Unicode block elements
  - Changed FFT processing values to sane defaults:
    - `FrequencyMultiplier`: 900000000 → 20
    - `LogarithmicMultiplier`: 4 → 1.0
   - Retained `PeakDecayRate` for compatibility with existing settings

### Files Added

- **Jammer.Core.Tests/VisualizerBucketTests.cs** - Unit tests for bucket color mapping
- **docs/visualizer-spectrum-plan.md** - Original plan document
- **docs/VISUALIZER_CHANGES.md** - This summary document

## New Features

### Per-Bar-Level Colors

Playing state (green → yellow → red):

| Bar Index | Character | Color   |
|----------|-----------|---------|
| 0        | ▁         | green   |
| 1        | ▂         | lime    |
| 2        | ▃         | olive   |
| 3        | ▄         | yellow  |
| 4        | ▅         | gold1   |
| 5        | ▆         | orange1 |
| 6        | ▇         | orange3 |
| 7        | █         | red     |

Paused state (muted versions):
darkgreen, olive, yellow, gold1, darkorange, orange3, red, darkred

### Level-Based Coloring

- Low bars are green.
- Mid-height bars are yellow.
- Full-height bars are red.
- Colors follow the current bar height and do not use peak hold.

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
    "UnicodeMap": ["▁", "▂", "▃", "▄", "▅", "▆", "▇", "█"],
    "PlayingColor": "white",
    "LowColor": "green",
    "MidColor": "yellow",
    "HighColor": "red",
    "PausedColor": "yellow",
    "PausedLowColor": "grey50",
    "PausedMidColor": "olive",
    "PausedHighColor": "darkgreen",
    "BarColors": ["green", "lime", "olive", "yellow", "gold1", "orange1", "orange3", "red"],
    "PausedBarColors": ["darkgreen", "olive", "yellow", "gold1", "darkorange", "orange3", "red", "darkred"]
  }
}
```

## To Continue Work

1. Test the visualizer with different music types
2. Adjust `PeakDecayRate` if color trail is too long/short
3. Consider adding configurable color themes
4. The `PeakDecayRate` decay is currently linear - could be made exponential for better effect
