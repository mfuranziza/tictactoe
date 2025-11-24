namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Enum representing the type of win condition
    /// </summary>
    public enum WinType
    {
        None,
        Row0,
        Row1,
        Row2,
        Col0,
        Col1,
        Col2,
        DiagonalMain,
        DiagonalAnti
    }

    /// <summary>
    /// Result of a win check
    /// </summary>
    public class WinResult
    {
        public bool HasWinner { get; set; }
        public CellState Winner { get; set; }
        public WinType WinType { get; set; }

        public WinResult()
        {
            HasWinner = false;
            Winner = CellState.Empty;
            WinType = WinType.None;
        }
    }

    /// <summary>
    /// Pure logic class for detecting win conditions
    /// No Unity dependencies
    /// </summary>
    public class WinDetector
    {
        // Win patterns: each array represents indices that form a winning line
        private static readonly int[][] WinPatterns = new int[][]
        {
            new int[] { 0, 1, 2 }, // Row 0
            new int[] { 3, 4, 5 }, // Row 1
            new int[] { 6, 7, 8 }, // Row 2
            new int[] { 0, 3, 6 }, // Col 0
            new int[] { 1, 4, 7 }, // Col 1
            new int[] { 2, 5, 8 }, // Col 2
            new int[] { 0, 4, 8 }, // Diagonal Main
            new int[] { 2, 4, 6 }  // Diagonal Anti
        };

        private static readonly WinType[] WinTypes = new WinType[]
        {
            WinType.Row0,
            WinType.Row1,
            WinType.Row2,
            WinType.Col0,
            WinType.Col1,
            WinType.Col2,
            WinType.DiagonalMain,
            WinType.DiagonalAnti
        };

        /// <summary>
        /// Checks if there's a winner on the current board
        /// </summary>
        public static WinResult CheckWinner(CellState[] board)
        {
            WinResult result = new WinResult();

            for (int i = 0; i < WinPatterns.Length; i++)
            {
                int[] pattern = WinPatterns[i];
                CellState first = board[pattern[0]];

                if (first == CellState.Empty)
                    continue;

                if (board[pattern[1]] == first && board[pattern[2]] == first)
                {
                    result.HasWinner = true;
                    result.Winner = first;
                    result.WinType = WinTypes[i];
                    return result;
                }
            }

            return result;
        }

        /// <summary>
        /// Checks if a specific player can win in one move
        /// Returns the index of the winning move, or -1 if none exists
        /// </summary>
        public static int FindWinningMove(CellState[] board, CellState player)
        {
            for (int i = 0; i < WinPatterns.Length; i++)
            {
                int[] pattern = WinPatterns[i];
                int emptyIndex = -1;
                int playerCount = 0;

                for (int j = 0; j < pattern.Length; j++)
                {
                    int cellIndex = pattern[j];
                    if (board[cellIndex] == player)
                    {
                        playerCount++;
                    }
                    else if (board[cellIndex] == CellState.Empty)
                    {
                        emptyIndex = cellIndex;
                    }
                }

                // If we have 2 of the player's marks and 1 empty, that's the winning move
                if (playerCount == 2 && emptyIndex != -1)
                {
                    return emptyIndex;
                }
            }

            return -1;
        }
    }
}
