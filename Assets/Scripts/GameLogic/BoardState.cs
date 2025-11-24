namespace TicTacToe.GameLogic
{
    /// <summary>
    /// Pure logic class that manages the Tic-Tac-Toe board state
    /// No Unity dependencies - can be unit tested easily
    /// </summary>
    public class BoardState
    {
        private CellState[] cells;
        public const int BoardSize = 9;

        public BoardState()
        {
            cells = new CellState[BoardSize];
            Reset();
        }

        /// <summary>
        /// Gets the state of a specific cell
        /// </summary>
        public CellState GetCell(int index)
        {
            if (index < 0 || index >= BoardSize)
                return CellState.Empty;
            return cells[index];
        }

        /// <summary>
        /// Sets a cell to a specific state
        /// </summary>
        public bool SetCell(int index, CellState state)
        {
            if (index < 0 || index >= BoardSize)
                return false;
            
            if (cells[index] != CellState.Empty)
                return false; // Cell already occupied

            cells[index] = state;
            return true;
        }

        /// <summary>
        /// Checks if a cell is available for placing a move
        /// </summary>
        public bool IsCellAvailable(int index)
        {
            return index >= 0 && index < BoardSize && cells[index] == CellState.Empty;
        }

        /// <summary>
        /// Gets a copy of the current board state
        /// </summary>
        public CellState[] GetBoardCopy()
        {
            CellState[] copy = new CellState[BoardSize];
            System.Array.Copy(cells, copy, BoardSize);
            return copy;
        }

        /// <summary>
        /// Resets the board to empty state
        /// </summary>
        public void Reset()
        {
            for (int i = 0; i < BoardSize; i++)
            {
                cells[i] = CellState.Empty;
            }
        }

        /// <summary>
        /// Checks if the board is full
        /// </summary>
        public bool IsFull()
        {
            for (int i = 0; i < BoardSize; i++)
            {
                if (cells[i] == CellState.Empty)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Gets all available cell indices
        /// </summary>
        public System.Collections.Generic.List<int> GetAvailableCells()
        {
            var available = new System.Collections.Generic.List<int>();
            for (int i = 0; i < BoardSize; i++)
            {
                if (cells[i] == CellState.Empty)
                    available.Add(i);
            }
            return available;
        }
    }
}
