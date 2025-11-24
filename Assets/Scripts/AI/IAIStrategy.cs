namespace TicTacToe.AI
{
    using TicTacToe.GameLogic;

    /// <summary>
    /// Interface for AI strategy implementations
    /// Uses the Strategy Pattern to allow different AI algorithms
    /// </summary>
    public interface IAIStrategy
    {
        /// <summary>
        /// Determines the AI's next move based on the current board state
        /// </summary>
        /// <param name="boardState">Current state of the game board</param>
        /// <param name="aiPlayer">The AI's player type (X or O)</param>
        /// <returns>Index of the cell to place the AI's move (0-8), or -1 if no valid move</returns>
        int GetAIMove(CellState[] boardState, CellState aiPlayer);
    }
}
