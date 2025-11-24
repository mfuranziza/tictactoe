using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TicTacToe.GameLogic;
using TicTacToe.AI;
using TMPro;

namespace TicTacToe.UI
{
    /// <summary>
    /// Main game controller that manages UI and coordinates game logic
    /// Updated to match your Unity hierarchy structure with Back to Menu button
    /// </summary>
    public class GameController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject grid; // Parent Grid object
        [SerializeField] private Button[] gridButtons = new Button[9]; // Exposed for manual assignment
        [SerializeField] private TextMeshProUGUI displayText; // Title text
        [SerializeField] private Button resetButton; // Reset button
        [SerializeField] private Button backToMenuButton; // Back to menu button
        [SerializeField] private GameObject strikeOuts; // Parent StrikeOuts object

        [Header("Player Symbols")]
        [SerializeField] private Sprite xSprite;
        [SerializeField] private Sprite oSprite;

        // Strikethrough objects - will be populated from StrikeOuts children
        private GameObject verticalStrikeL;
        private GameObject verticalStrikeM;
        private GameObject verticalStrikeR;
        private GameObject horizontalStrikeU;
        private GameObject horizontalStrikeM;
        private GameObject horizontalStrikeD;
        private GameObject crossStrike1;
        private GameObject crossStrike2;

        // Game logic components
        private BoardState boardState;
        private TurnManager turnManager;
        private IAIStrategy aiStrategy;
        private bool gameEnded;
        private bool isAIThinking;

        void Start()
        {
            PopulateReferences();
            InitializeGame();
            SetupUI();
        }

        /// <summary>
        /// Populates button and strikethrough references from hierarchy
        /// Only auto-populates buttons if not manually assigned
        /// </summary>
        private void PopulateReferences()
        {
            // Get all buttons from Grid only if not manually assigned
            if (grid != null && (gridButtons[0] == null || gridButtons.Length != 9))
            {
                for (int i = 0; i < grid.transform.childCount && i < 9; i++)
                {
                    Transform child = grid.transform.GetChild(i);
                    Button button = child.GetComponent<Button>();
                    if (button != null)
                    {
                        gridButtons[i] = button;
                    }
                }
            }

            // Get all strikethrough objects from StrikeOuts
            if (strikeOuts != null)
            {
                // Find strikethroughs by name
                verticalStrikeL = FindChildByName(strikeOuts.transform, "VerticalStrikeL");
                verticalStrikeM = FindChildByName(strikeOuts.transform, "VerticalStrikeM");
                verticalStrikeR = FindChildByName(strikeOuts.transform, "VerticalStrikeR");
                horizontalStrikeU = FindChildByName(strikeOuts.transform, "HorizontalStrikeU");
                horizontalStrikeM = FindChildByName(strikeOuts.transform, "HorizontalStrikeM");
                horizontalStrikeD = FindChildByName(strikeOuts.transform, "HorizontalStrikeD");
                crossStrike1 = FindChildByName(strikeOuts.transform, "CrossStrike1");
                crossStrike2 = FindChildByName(strikeOuts.transform, "CrossStrike2");
            }
        }

        /// <summary>
        /// Helper method to find child by name
        /// </summary>
        private GameObject FindChildByName(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            return child != null ? child.gameObject : null;
        }

        /// <summary>
        /// Initializes the game logic components
        /// </summary>
        private void InitializeGame()
        {
            boardState = new BoardState();
            turnManager = new TurnManager();
            aiStrategy = new RuleBasedAIStrategy();
            gameEnded = false;
            isAIThinking = false;

            HideAllStrikethroughs();
            UpdateTurnDisplay();
        }

        /// <summary>
        /// Sets up UI button listeners
        /// </summary>
        private void SetupUI()
        {
            // Setup grid buttons
            for (int i = 0; i < gridButtons.Length; i++)
            {
                if (gridButtons[i] != null)
                {
                    int index = i; // Capture for closure
                    gridButtons[i].onClick.AddListener(() => OnGridClicked(index));
                    
                    // Clear button images
                    Image buttonImage = gridButtons[i].GetComponent<Image>();
                    if (buttonImage != null)
                    {
                        buttonImage.sprite = null;
                        buttonImage.color = new Color(1, 1, 1, 0); // Transparent
                    }
                }
            }

            // Setup reset button
            if (resetButton != null)
            {
                resetButton.onClick.AddListener(ReloadGame);
            }

            // Setup back to menu button
            if (backToMenuButton != null)
            {
                backToMenuButton.onClick.AddListener(BackToMainMenu);
            }
        }

        /// <summary>
        /// Handles grid button click
        /// </summary>
        private void OnGridClicked(int index)
        {
            // Prevent clicks if game ended or AI is thinking
            if (gameEnded || isAIThinking)
                return;

            // Check if it's AI's turn in Human vs AI mode
            if (GameSettings.Instance.GameMode == GameMode.HumanVsAI && 
                turnManager.CurrentPlayer == CellState.O)
                return; // Don't allow human to play AI's turn

            // Try to place the move
            if (boardState.SetCell(index, turnManager.CurrentPlayer))
            {
                UpdateCellUI(index, turnManager.CurrentPlayer);
                ProcessTurn();
            }
        }

        /// <summary>
        /// Processes the current turn and checks for end conditions
        /// </summary>
        private void ProcessTurn()
        {
            // Check for winner
            WinResult winResult = WinDetector.CheckWinner(boardState.GetBoardCopy());
            if (winResult.HasWinner)
            {
                EndGame(winResult);
                return;
            }

            // Check for draw
            if (boardState.IsFull())
            {
                EndGameDraw();
                return;
            }

            // Continue to next turn
            turnManager.NextTurn();
            UpdateTurnDisplay();

            // If it's AI's turn, trigger AI move
            if (GameSettings.Instance.GameMode == GameMode.HumanVsAI && 
                turnManager.CurrentPlayer == CellState.O && !gameEnded)
            {
                Invoke(nameof(ExecuteAIMove), 0.5f); // Small delay for better UX
            }
        }

        /// <summary>
        /// Executes the AI's move
        /// </summary>
        private void ExecuteAIMove()
        {
            isAIThinking = true;

            int aiMove = aiStrategy.GetAIMove(boardState.GetBoardCopy(), CellState.O);
            
            if (aiMove != -1 && boardState.SetCell(aiMove, CellState.O))
            {
                UpdateCellUI(aiMove, CellState.O);
            }

            isAIThinking = false;
            ProcessTurn();
        }

        /// <summary>
        /// Updates the visual representation of a cell
        /// </summary>
        private void UpdateCellUI(int index, CellState state)
        {
            if (gridButtons[index] != null)
            {
                Image buttonImage = gridButtons[index].GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.sprite = (state == CellState.X) ? xSprite : oSprite;
                    buttonImage.color = Color.white;
                }
            }
        }

        /// <summary>
        /// Updates the title text to show current turn
        /// </summary>
        private void UpdateTurnDisplay()
        {
            if (gameEnded || displayText == null)
                return;

            string playerName = (turnManager.CurrentPlayer == CellState.X) ? "X" : "O";
            displayText.text = "Player " + playerName + "'s Turn";
        }

        /// <summary>
        /// Ends the game with a winner
        /// </summary>
        private void EndGame(WinResult winResult)
        {
            gameEnded = true;
            string winner = (winResult.Winner == CellState.X) ? "X" : "O";
            
            if (displayText != null)
            {
                displayText.text = "Player " + winner + " Wins!";
            }
            
            ShowStrikethrough(winResult.WinType);
        }

        /// <summary>
        /// Ends the game in a draw
        /// </summary>
        private void EndGameDraw()
        {
            gameEnded = true;
            
            if (displayText != null)
            {
                displayText.text = "Draw!";
            }
        }

        /// <summary>
        /// Shows the appropriate strikethrough for the win type
        /// Mapped to your hierarchy names
        /// FIXED: CrossStrike1 and CrossStrike2 swapped to match actual positions
        /// </summary>
        private void ShowStrikethrough(WinType winType)
        {
            HideAllStrikethroughs();

            switch (winType)
            {
                case WinType.Row0:
                    // Top row
                    if (horizontalStrikeU != null) horizontalStrikeU.SetActive(true);
                    break;
                case WinType.Row1:
                    // Middle row
                    if (horizontalStrikeM != null) horizontalStrikeM.SetActive(true);
                    break;
                case WinType.Row2:
                    // Bottom row
                    if (horizontalStrikeD != null) horizontalStrikeD.SetActive(true);
                    break;
                case WinType.Col0:
                    // Left column
                    if (verticalStrikeL != null) verticalStrikeL.SetActive(true);
                    break;
                case WinType.Col1:
                    // Middle column
                    if (verticalStrikeM != null) verticalStrikeM.SetActive(true);
                    break;
                case WinType.Col2:
                    // Right column
                    if (verticalStrikeR != null) verticalStrikeR.SetActive(true);
                    break;
                case WinType.DiagonalMain:
                    // Top-left to bottom-right (\) - cells 0,4,8
                    // SWAPPED: Using CrossStrike2 because it's positioned correctly
                    if (crossStrike2 != null) crossStrike2.SetActive(true);
                    break;
                case WinType.DiagonalAnti:
                    // Top-right to bottom-left (/) - cells 2,4,6
                    // SWAPPED: Using CrossStrike1 because it's positioned correctly
                    if (crossStrike1 != null) crossStrike1.SetActive(true);
                    break;
            }
        }

        /// <summary>
        /// Hides all strikethrough objects
        /// </summary>
        private void HideAllStrikethroughs()
        {
            if (verticalStrikeL != null) verticalStrikeL.SetActive(false);
            if (verticalStrikeM != null) verticalStrikeM.SetActive(false);
            if (verticalStrikeR != null) verticalStrikeR.SetActive(false);
            if (horizontalStrikeU != null) horizontalStrikeU.SetActive(false);
            if (horizontalStrikeM != null) horizontalStrikeM.SetActive(false);
            if (horizontalStrikeD != null) horizontalStrikeD.SetActive(false);
            if (crossStrike1 != null) crossStrike1.SetActive(false);
            if (crossStrike2 != null) crossStrike2.SetActive(false);
        }

        /// <summary>
        /// Reloads/resets the game
        /// </summary>
        private void ReloadGame()
        {
            boardState.Reset();
            turnManager.Reset();
            gameEnded = false;
            isAIThinking = false;

            // Clear all grid buttons
            for (int i = 0; i < gridButtons.Length; i++)
            {
                if (gridButtons[i] != null)
                {
                    Image buttonImage = gridButtons[i].GetComponent<Image>();
                    if (buttonImage != null)
                    {
                        buttonImage.sprite = null;
                        buttonImage.color = new Color(1, 1, 1, 0);
                    }
                }
            }

            HideAllStrikethroughs();
            UpdateTurnDisplay();
        }

        /// <summary>
        /// Returns to the main menu scene
        /// Settings are preserved via GameSettings singleton
        /// </summary>
        private void BackToMainMenu()
        {
            Debug.Log("Returning to Main Menu");
            Debug.Log("Current Settings - Game Mode: " + GameSettings.Instance.GameMode);
            
            // Load the main menu scene
            SceneManager.LoadScene("MainMenu");
        }
    }
}