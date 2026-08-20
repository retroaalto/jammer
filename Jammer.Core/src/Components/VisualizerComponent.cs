using Spectre.Console;

namespace Jammer.Components
{
    /// <summary>
    /// Component responsible for rendering the audio visualizer
    /// Extracted from TUI.DrawVisualizer method
    /// </summary>
    public class VisualizerComponent : IDirectRenderer, IStatefulComponent
    {
        private bool _isPlaying;

        public VisualizerComponent()
        {
            UpdateState();
        }

        public void UpdateState()
        {
            _isPlaying = Start.state == MainStates.playing || Start.state == MainStates.play;
        }

        public (int X, int Y) CalculatePosition(LayoutConfig layout)
        {
            return layout.GetVisualizerPosition();
        }

        public void RenderDirect(LayoutConfig layout)
        {
            var footer = layout.GetPlayerFooterBounds();
            int visualWidth = layout.CalculateVisualWidth();
            string[] rows = Visual.GetSongVisual(visualWidth, _isPlaying).Split('\n');
            for (int row = 0; row < footer.VisualizerHeight; row++)
            {
                AnsiConsole.Cursor.SetPosition(footer.X, footer.VisualizerTopY + row);
                AnsiConsole.Write(new string(' ', footer.Width));
                AnsiConsole.Cursor.SetPosition(footer.X, footer.VisualizerTopY + row);
                if (row < rows.Length)
                {
                    AnsiConsole.Markup(rows[row]);
                }
            }
        }

        /// <summary>
        /// Renders the visualizer directly to console at the calculated position
        /// </summary>
        /// <param name="layout">Layout configuration for positioning</param>
        public static void DrawVisualizerToConsole(LayoutConfig layout)
        {
            var component = new VisualizerComponent();
            component.RenderDirect(layout);
        }

        /// <summary>
        /// Checks if visualizer should be rendered based on preferences
        /// </summary>
        /// <returns>True if visualizer should be shown</returns>
        public static bool ShouldShowVisualizer()
        {
            return Preferences.isVisualizer;
        }
    }
}
