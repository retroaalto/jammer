namespace Jammer.Core.Tests;

public sealed class PlayerFooterLayoutTests
{
    [Fact]
    public void Footer_UsesSharedInteriorRows()
    {
        var layout = new LayoutConfig(120, 40);

        var footer = layout.GetPlayerFooterBounds();

        Assert.Equal(2, footer.X);
        Assert.Equal(116, footer.Width);
        Assert.Equal(34, footer.VisualizerTopY);
        Assert.Equal(2, footer.VisualizerHeight);
        Assert.Equal(36, footer.ProgressY);
        Assert.Equal(111, layout.CalculateProgressBarWidth());
    }

    [Fact]
    public void VisualizerWidthProducesExactlyTheFooterWidth()
    {
        var layout = new LayoutConfig(120, 40);

        Assert.Equal(116, layout.CalculateVisualWidth());
    }
}
