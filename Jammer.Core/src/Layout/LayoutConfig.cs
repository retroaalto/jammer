namespace Jammer
{
    public readonly record struct PlayerFooterBounds(
        int X,
        int Width,
        int VisualizerTopY,
        int VisualizerHeight,
        int ProgressY);

    public class LayoutConfig
    {
        // Magic number constants from TUI.cs analysis
        public const int MAIN_TABLE_WIDTH_OFFSET = 8;      // consoleWidth - 8
        public const int PLAYLIST_NAME_WIDTH_OFFSET = 20;  // consoleWidth - 20
        public const int PROGRESS_BAR_WIDTH_OFFSET = 10;   // consoleWidth - 10
        public const int DEFAULT_VIEW_MAGIC_INDEX = 18;    // magicIndex = 18 for default view
        public const int ALL_VIEW_MAGIC_INDEX = 22;        // magicIndex = 22 for all view
        public const int PLAYER_FRAME_PADDING = 2;
        public const int VISUALIZER_Y_OFFSET = 6;          // consoleHeight - 6
        public const int TIME_Y_OFFSET = 4;                // consoleHeight - 4
        public const int MAGIC_INDEX_NO_PLAYLIST_ADJUSTMENT = 2;  // magicIndex -= 2
        public const int MAGIC_INDEX_VISUALIZER_ADJUSTMENT = 2;   // reserve two rows for visualizer

        private readonly int _consoleWidth;
        private readonly int _consoleHeight;

        public LayoutConfig(int consoleWidth, int consoleHeight)
        {
            _consoleWidth = consoleWidth;
            _consoleHeight = consoleHeight;
        }

        public int ConsoleWidth => _consoleWidth;
        public int ConsoleHeight => _consoleHeight;

        // Responsive calculation methods
        public int CalculateMainTableWidth()
        {
            return _consoleWidth - MAIN_TABLE_WIDTH_OFFSET;
        }

        public int CalculatePlaylistNameWidth()
        {
            return _consoleWidth - PLAYLIST_NAME_WIDTH_OFFSET;
        }

        public int CalculateProgressBarWidth()
        {
            // The initial Spectre table adds cell padding around this content.
            return Math.Max(1, GetPlayerFooterBounds().Width - 5);
        }

        public int CalculateTableRowCount(ViewType viewType, bool hasVisualizer, bool hasPlaylist = true, int songsCount = 0)
        {
            int magicIndex;
            
            if (viewType == ViewType.Default)
            {
                magicIndex = DEFAULT_VIEW_MAGIC_INDEX;
                if (!hasPlaylist)
                {
                    magicIndex -= MAGIC_INDEX_NO_PLAYLIST_ADJUSTMENT;
                }
                if (hasVisualizer)
                {
                    magicIndex += MAGIC_INDEX_VISUALIZER_ADJUSTMENT;
                }
            }
            else // ViewType.All
            {
                magicIndex = ALL_VIEW_MAGIC_INDEX;
                if (hasVisualizer)
                {
                    magicIndex += MAGIC_INDEX_VISUALIZER_ADJUSTMENT;
                }
                // Adjust for playlists with less than 5 songs
                if (songsCount < 5)
                {
                    magicIndex += songsCount - 5;
                }
            }

            int tableRowCount = _consoleHeight - magicIndex;
            return tableRowCount < 0 ? 0 : tableRowCount;
        }

        public PlayerFooterBounds GetPlayerFooterBounds()
        {
            int x = PLAYER_FRAME_PADDING;
            int width = Math.Max(1, _consoleWidth - (PLAYER_FRAME_PADDING * 2));
            return new PlayerFooterBounds(
                x,
                width,
                _consoleHeight - VISUALIZER_Y_OFFSET,
                2,
                _consoleHeight - TIME_Y_OFFSET);
        }

        public (int X, int Y) GetVisualizerPosition()
        {
            var footer = GetPlayerFooterBounds();
            return (footer.X, footer.VisualizerTopY);
        }

        public (int X, int Y) GetTimePosition()
        {
            var footer = GetPlayerFooterBounds();
            return (footer.X, footer.ProgressY);
        }

        public int CalculateVisualWidth()
        {
            return GetPlayerFooterBounds().Width;
        }

        public int CalculateTopMessageWidth(int messageLength)
        {
            return _consoleWidth - messageLength - 4; // 4 accounts for border/padding
        }
    }

    public enum ViewType
    {
        Default,
        All
    }
}
