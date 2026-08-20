namespace Jammer.Core.Tests;

public sealed class VisualizerBucketTests
{
    [Fact]
    public void GetBarCharacters_UsesTwoRowsForSixteenLevels()
    {
        var map = new[] { "▁", "▂", "▃", "▄", "▅", "▆", "▇", "█" };

        Assert.Equal((' ', ' '), Visual.GetBarCharacters(0, map));
        Assert.Equal((' ', '▁'), Visual.GetBarCharacters(1, map));
        Assert.Equal((' ', '█'), Visual.GetBarCharacters(8, map));
        Assert.Equal(('▁', '█'), Visual.GetBarCharacters(9, map));
        Assert.Equal(('▇', '█'), Visual.GetBarCharacters(15, map));
    }

    [Fact]
    public void BucketColor_Playing_BarIndex_UsesBarColors()
    {
        // Arrange
        var theme = new Themes.VisualizerTheme
        {
            BarColors = new[] { "green", "lime", "olive", "yellow", "gold1", "orange1", "orange3", "red" }
        };

        // Act & Assert
        Assert.Equal("green", Themes.BucketColor(theme, isPlaying: true, barIndex: 0));
        Assert.Equal("lime", Themes.BucketColor(theme, isPlaying: true, barIndex: 1));
        Assert.Equal("olive", Themes.BucketColor(theme, isPlaying: true, barIndex: 2));
        Assert.Equal("yellow", Themes.BucketColor(theme, isPlaying: true, barIndex: 3));
        Assert.Equal("gold1", Themes.BucketColor(theme, isPlaying: true, barIndex: 4));
        Assert.Equal("orange1", Themes.BucketColor(theme, isPlaying: true, barIndex: 5));
        Assert.Equal("orange3", Themes.BucketColor(theme, isPlaying: true, barIndex: 6));
        Assert.Equal("red", Themes.BucketColor(theme, isPlaying: true, barIndex: 7));
    }

    [Fact]
    public void BucketColor_Paused_BarIndex_UsesPausedBarColors()
    {
        // Arrange
        var theme = new Themes.VisualizerTheme
        {
            PausedBarColors = new[] { "darkgreen", "olive", "yellow", "gold1", "darkorange", "orange3", "red", "darkred" }
        };

        // Act & Assert
        Assert.Equal("darkgreen", Themes.BucketColor(theme, isPlaying: false, barIndex: 0));
        Assert.Equal("olive", Themes.BucketColor(theme, isPlaying: false, barIndex: 1));
        Assert.Equal("yellow", Themes.BucketColor(theme, isPlaying: false, barIndex: 2));
        Assert.Equal("gold1", Themes.BucketColor(theme, isPlaying: false, barIndex: 3));
        Assert.Equal("darkorange", Themes.BucketColor(theme, isPlaying: false, barIndex: 4));
        Assert.Equal("orange3", Themes.BucketColor(theme, isPlaying: false, barIndex: 5));
        Assert.Equal("red", Themes.BucketColor(theme, isPlaying: false, barIndex: 6));
        Assert.Equal("darkred", Themes.BucketColor(theme, isPlaying: false, barIndex: 7));
    }

    [Fact]
    public void BucketColor_FallbackTo3Bucket_WhenNoBarColors()
    {
        // Arrange - theme with old 3-bucket colors (no BarColors array)
        var theme = new Themes.VisualizerTheme
        {
            LowColor = "green",
            MidColor = "yellow",
            HighColor = "red"
        };

        // Act & Assert - barIndex 0-2 should return LowColor
        Assert.Equal("green", Themes.BucketColor(theme, isPlaying: true, barIndex: 0));
        Assert.Equal("green", Themes.BucketColor(theme, isPlaying: true, barIndex: 1));
        Assert.Equal("green", Themes.BucketColor(theme, isPlaying: true, barIndex: 2));

        // barIndex 3-5 should return MidColor
        Assert.Equal("yellow", Themes.BucketColor(theme, isPlaying: true, barIndex: 3));
        Assert.Equal("yellow", Themes.BucketColor(theme, isPlaying: true, barIndex: 4));
        Assert.Equal("yellow", Themes.BucketColor(theme, isPlaying: true, barIndex: 5));

        // barIndex 6-8 should return HighColor
        Assert.Equal("red", Themes.BucketColor(theme, isPlaying: true, barIndex: 6));
        Assert.Equal("red", Themes.BucketColor(theme, isPlaying: true, barIndex: 7));
        Assert.Equal("red", Themes.BucketColor(theme, isPlaying: true, barIndex: 8));
    }

    [Fact]
    public void BucketColor_FallbackToSingleColor_WhenNoBarColorsOr3Bucket()
    {
        // Arrange - theme with only PlayingColor/PausedColor set (legacy theme)
        var theme = new Themes.VisualizerTheme
        {
            PlayingColor = "cyan",
            PausedColor = "grey"
        };

        // Act & Assert - should fall back to single color
        Assert.Equal("cyan", Themes.BucketColor(theme, isPlaying: true, barIndex: 0));
        Assert.Equal("cyan", Themes.BucketColor(theme, isPlaying: true, barIndex: 5));
        Assert.Equal("cyan", Themes.BucketColor(theme, isPlaying: true, barIndex: 8));
        Assert.Equal("grey", Themes.BucketColor(theme, isPlaying: false, barIndex: 0));
        Assert.Equal("grey", Themes.BucketColor(theme, isPlaying: false, barIndex: 5));
    }

    [Fact]
    public void BucketColor_Paused_FallbackTo3Bucket_WhenNoPausedBarColors()
    {
        // Arrange - theme with old 3-bucket colors but no PausedBarColors
        var theme = new Themes.VisualizerTheme
        {
            PausedLowColor = "grey50",
            PausedMidColor = "olive",
            PausedHighColor = "darkgreen"
        };

        // Act & Assert
        Assert.Equal("grey50", Themes.BucketColor(theme, isPlaying: false, barIndex: 0));
        Assert.Equal("grey50", Themes.BucketColor(theme, isPlaying: false, barIndex: 2));
        Assert.Equal("olive", Themes.BucketColor(theme, isPlaying: false, barIndex: 3));
        Assert.Equal("olive", Themes.BucketColor(theme, isPlaying: false, barIndex: 5));
        Assert.Equal("darkgreen", Themes.BucketColor(theme, isPlaying: false, barIndex: 6));
        Assert.Equal("darkgreen", Themes.BucketColor(theme, isPlaying: false, barIndex: 8));
    }
}
