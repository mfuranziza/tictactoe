using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace TicTacToe.UI
{
    /// <summary>
    /// Manages the Settings UI and applies settings to GameSettings
    /// Includes dropdown, slider, and toggle controls
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        [Header("UI Controls")]
        [SerializeField] private TMP_Dropdown gameModeDropdown;
        [SerializeField] private Slider aiDifficultySlider;
        [SerializeField] private TextMeshProUGUI difficultyLabel;
        [SerializeField] private Toggle soundToggle;
        
        [Header("Navigation")]
        [SerializeField] private Button backButton;

        void Start()
        {
            InitializeControls();
            LoadCurrentSettings();
        }

        /// <summary>
        /// Initializes UI control listeners
        /// </summary>
        private void InitializeControls()
        {
            if (gameModeDropdown != null)
            {
                gameModeDropdown.onValueChanged.AddListener(OnGameModeChanged);
            }

            if (aiDifficultySlider != null)
            {
                aiDifficultySlider.onValueChanged.AddListener(OnDifficultyChanged);
            }

            if (soundToggle != null)
            {
                soundToggle.onValueChanged.AddListener(OnSoundToggled);
            }

            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackButtonClicked);
            }
        }

        /// <summary>
        /// Loads current settings from GameSettings and updates UI
        /// </summary>
        private void LoadCurrentSettings()
        {
            // Load Game Mode
            if (gameModeDropdown != null)
            {
                gameModeDropdown.value = (int)GameSettings.Instance.GameMode;
            }

            // Load AI Difficulty
            if (aiDifficultySlider != null)
            {
                aiDifficultySlider.value = GameSettings.Instance.AIDifficulty;
                UpdateDifficultyLabel(GameSettings.Instance.AIDifficulty);
            }

            // Load Sound Setting
            if (soundToggle != null)
            {
                soundToggle.isOn = GameSettings.Instance.SoundEnabled;
            }
        }

        /// <summary>
        /// Handle game mode dropdown change
        /// </summary>
        private void OnGameModeChanged(int value)
        {
            GameSettings.Instance.GameMode = (GameMode)value;
            Debug.Log("Game Mode changed to: " + GameSettings.Instance.GameMode);

            // Show/hide difficulty slider based on mode
            if (aiDifficultySlider != null)
            {
                aiDifficultySlider.gameObject.SetActive(value == 1); // Show only for Human vs AI
            }
            if (difficultyLabel != null)
            {
                difficultyLabel.gameObject.SetActive(value == 1);
            }
        }

        /// <summary>
        /// Handle AI difficulty slider change
        /// </summary>
        private void OnDifficultyChanged(float value)
        {
            int difficulty = Mathf.RoundToInt(value);
            GameSettings.Instance.AIDifficulty = difficulty;
            UpdateDifficultyLabel(difficulty);
        }

        /// <summary>
        /// Updates the difficulty label text
        /// </summary>
        private void UpdateDifficultyLabel(int difficulty)
        {
            if (difficultyLabel != null)
            {
                string[] labels = { "Easy", "Medium", "Hard" };
                difficultyLabel.text = "AI Difficulty: " + labels[Mathf.Clamp(difficulty, 0, 2)];
            }
        }

        /// <summary>
        /// Handle sound toggle change
        /// </summary>
        private void OnSoundToggled(bool isOn)
        {
            GameSettings.Instance.SoundEnabled = isOn;
            Debug.Log("Sound " + (isOn ? "Enabled" : "Disabled"));
            
            // Here you would typically enable/disable audio sources
            AudioListener.volume = isOn ? 1.0f : 0.0f;
        }

        /// <summary>
        /// Handle back button click - returns to main menu with saved settings
        /// </summary>
        private void OnBackButtonClicked()
        {
            Debug.Log("Returning to Main Menu. Settings saved:");
            Debug.Log("- Game Mode: " + GameSettings.Instance.GameMode);
            Debug.Log("- AI Difficulty: " + GameSettings.Instance.AIDifficulty);
            Debug.Log("- Sound: " + GameSettings.Instance.SoundEnabled);
            
            // Load the main menu scene
            SceneManager.LoadScene("MainMenu");
        }
    }
}