namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Manages turn order and current player
    /// Pure logic - no Unity dependencies
    /// </summary>
    public class TurnManager
    {
        private CellState currentPlayer;

        public TurnManager()
        {
            currentPlayer = CellState.X; // X always starts
        }

        /// <summary>
        /// Gets the current player
        /// </summary>
        public CellState CurrentPlayer
        {
            get { return currentPlayer; }
        }

        /// <summary>
        /// Switches to the next player
        /// </summary>
        public void NextTurn()
        {
            currentPlayer = (currentPlayer == CellState.X) ? CellState.O : CellState.X;
        }

        /// <summary>
        /// Resets to the starting player (X)
        /// </summary>
        public void Reset()
        {
            currentPlayer = CellState.X;
        }

        /// <summary>
        /// Gets the opponent of the current player
        /// </summary>
        public CellState GetOpponent()
        {
            return (currentPlayer == CellState.X) ? CellState.O : CellState.X;
        }
    }
}
