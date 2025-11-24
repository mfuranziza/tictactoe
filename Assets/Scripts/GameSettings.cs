namespace TicTacToe
{
    /// <summary>
    /// Game mode options
    /// </summary>
    public enum GameMode
    {
        HumanVsHuman,
        HumanVsAI
    }

    /// <summary>
    /// Stores game configuration settings
    /// Singleton pattern for easy access across scenes
    /// </summary>
    public class GameSettings
    {
        private static GameSettings instance;

        public static GameSettings Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameSettings();
                }
                return instance;
            }
        }

        // Settings properties
        public GameMode GameMode { get; set; }
        public int AIDifficulty { get; set; } // 0-2: Easy, Medium, Hard (for future expansion)
        public bool SoundEnabled { get; set; }

        private GameSettings()
        {
            // Default values
            GameMode = GameMode.HumanVsHuman;
            AIDifficulty = 1; // Medium
            SoundEnabled = true;
        }
    }
}
