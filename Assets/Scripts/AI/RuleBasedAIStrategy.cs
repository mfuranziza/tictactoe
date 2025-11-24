namespace TicTacToe.AI
{
    using TicTacToe.GameLogic;
    using System.Collections.Generic;

    /// <summary>
    /// Rule-based AI Strategy Implementation
    /// 
    /// ALGORITHM DESIGN:
    /// The AI follows a three-step decision process:
    /// 
    /// 1. WIN CHECK: First, scan the board for any move that would result in an immediate win.
    ///    If such a move exists, select it to win the game.
    /// 
    /// 2. BLOCK CHECK: If no winning move exists, check if the opponent can win on their next turn.
    ///    If the opponent has a winning move available, block it by taking that cell.
    /// 
    /// 3. FALLBACK (RANDOM): If neither a winning move nor a blocking move is necessary,
    ///    select a random available cell from the remaining empty cells.
    /// 
    /// This algorithm ensures the AI plays defensively while taking opportunities to win,
    /// providing a challenging experience for the human player.
    /// </summary>
    public class RuleBasedAIStrategy : IAIStrategy
    {
        private System.Random random;

        public RuleBasedAIStrategy()
        {
            random = new System.Random();
        }

        /// <summary>
        /// Implements the AI decision algorithm
        /// </summary>
        public int GetAIMove(CellState[] boardState, CellState aiPlayer)
        {
            // Determine opponent
            CellState opponent = (aiPlayer == CellState.X) ? CellState.O : CellState.X;

            // Step 1: Check for winning move
            int winningMove = WinDetector.FindWinningMove(boardState, aiPlayer);
            if (winningMove != -1)
            {
                return winningMove; // Take the winning move
            }

            // Step 2: Check for blocking move
            int blockingMove = WinDetector.FindWinningMove(boardState, opponent);
            if (blockingMove != -1)
            {
                return blockingMove; // Block the opponent's winning move
            }

            // Step 3: Fallback - select random available cell
            List<int> availableCells = new List<int>();
            for (int i = 0; i < boardState.Length; i++)
            {
                if (boardState[i] == CellState.Empty)
                {
                    availableCells.Add(i);
                }
            }

            if (availableCells.Count == 0)
                return -1; // No available moves

            // Return a random available cell
            int randomIndex = random.Next(availableCells.Count);
            return availableCells[randomIndex];
        }
    }
}
